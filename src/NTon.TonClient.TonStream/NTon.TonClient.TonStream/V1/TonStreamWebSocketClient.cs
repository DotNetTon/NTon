using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using NTon.TonClient.DataStreams;
using NTon.TonClient.JsonRpc;

namespace NTon.TonClient.TonStream.V1;

public class TonStreamWebSocketClient : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// The version of the TON Stream API.
    /// </summary>
    public const int Version = 1;
    public Uri EndPoint { get; }
    public bool IsConnected => !_isDisposed && _client?.State == WebSocketState.Open;
    public bool CanReconnect { get; private set; }
    public TimeSpan ReconnectTimeout
    {
        get;
        set
        {
            field = value;
            CanReconnect = value >= TimeSpan.Zero;
        }
    } = Timeout.InfiniteTimeSpan;
    public BlockSubscription BlockSubscription { get; }
    public AccountSubscription AccountSubscription { get; }
    public event IDataStream.ErrorEvent OnError = delegate { };

    private readonly IStreamingSubscription[] _subscriptions;
    private readonly string? _apiKey;
    private readonly ConcurrentDictionary<JsonRpcId, TaskCompletionSource<JsonElement>> _requests = [];
    private readonly CancellationTokenSource _cts = new();
    private ClientWebSocket? _client;
    private volatile int _connecting;
    private long _rpcSequence;
    private bool _isDisposed;
    public TonStreamWebSocketClient(Uri server, string? apiKey = null)
    {
        _apiKey = apiKey;
        EndPoint = server;
        BlockSubscription = new(this);
        AccountSubscription = new(this);
        _subscriptions = [
            BlockSubscription,
            AccountSubscription
        ];
    }
    public TonStreamWebSocketClient(string? apiKey = null) : this(NetworkType.Main, apiKey) { }
    public TonStreamWebSocketClient(NetworkType networkType, string? apiKey = null)
        : this(TonStreamEndPoint.GetUri("ws", Version, "wss", networkType), apiKey) { }
    internal TonStreamWebSocketClient(RestClient restClient)
        : this(restClient.EndPoint, restClient.ApiKey)
    {
        UriBuilder builder = new(restClient.EndPoint)
        {
            Scheme = restClient.EndPoint.Scheme switch
            {
                "https" => "wss",
                "http" => "ws",
                _ => throw new ArgumentException($"Unknow protocol '{restClient.EndPoint.Scheme}'.")
            },
            Path = $"ws/v{Version}/"
        };

        EndPoint = builder.Uri;
    }

    /// <summary>
    /// Connects to WebSocket API endpoint.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException"/>
    /// <exception cref="ObjectDisposedException"/>
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (Interlocked.CompareExchange(ref _connecting, 1, 0) == 1)
            throw new InvalidOperationException("The connection is being established now.");

        try
        {
            await InternalConnectAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _connecting = 0;
        }
    }
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_client is null || _client.State != WebSocketState.Open)
            throw new InvalidOperationException("The websocket is not connected.");

        await _client.CloseAsync(
            WebSocketCloseStatus.NormalClosure,
            string.Empty,
            cancellationToken
        ).ConfigureAwait(false);
    }
    private async Task InternalConnectAsync(CancellationToken cancellationToken)
    {
        _client?.Dispose();
        _client = new();
        _rpcSequence = 0;

        _client.Options.DangerousDeflateOptions = new();

        if (!string.IsNullOrEmpty(_apiKey))
            _client.Options.SetRequestHeader(TonStreamEndPoint.ApiKeyHeaderName, _apiKey);

        await _client.ConnectAsync(EndPoint, cancellationToken).ConfigureAwait(false);

        _ = ReadLoop();
    }
    public async Task<TimeSpan> Ping(CancellationToken cancellationToken = default)
    {
        long sendTicks = DateTime.UtcNow.Ticks;
        long responseTicks = await ExecuteRequest<long>(
            StreamingMethod.Ping,
            sendTicks,
            cancellationToken
        ).ConfigureAwait(false);
        long receiveTicks = DateTime.UtcNow.Ticks;

        if (sendTicks != responseTicks)
            throw new TonStreamException($"Ping response ticks ({responseTicks}) is not equals to send ticks ({sendTicks}).");

        return TimeSpan.FromTicks(receiveTicks - sendTicks);
    }

    /// <summary>
    /// Executes a JSON RPC request.
    /// </summary>
    /// <param name="method">A JSON RPC request method name.</param>
    /// <param name="params">A JSON RPC request parameters.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="TonStreamException"/>
    /// <inheritdoc cref="ClientWebSocket.SendAsync(ArraySegment{byte}, WebSocketMessageType, bool, CancellationToken)" path="/exception"/>
    public async Task<T?> ExecuteRequest<T>(string method, object? @params = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_client?.State != WebSocketState.Open)
            throw new InvalidOperationException("The websocket is not connected.");

        JsonRpcId id = Interlocked.Increment(ref _rpcSequence);
        JsonRpcMessage request = JsonRpcMessage.CreateRequest(id, method, @params);
        string json = JsonSerializer.Serialize(request, RestClient.JsonSettings);
        byte[] data = Encoding.UTF8.GetBytes(json);
        TaskCompletionSource<JsonElement> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        _requests.TryAdd(id, tcs);
        await _client.SendAsync(data, WebSocketMessageType.Text, true, cancellationToken).ConfigureAwait(false);
        JsonElement responseData = await tcs.Task.ConfigureAwait(false);

        return responseData.Deserialize<T>();
    }
    protected virtual void OnRpcResponse(JsonRpcMessage message)
    {
        if (!message.Id.HasValue)
        {
            if (message.Params is not JsonElement notificationData)
                return;

            if (message.Error is not null)
            {
                OnError(new TonStreamException(message.Error.Value));
            }
            else if (message.Method is not null)
            {
                for (int i = 0; i < _subscriptions.Length; i++)
                {
                    IStreamingSubscription subscription = _subscriptions[i];

                    if (message.Method == subscription.NotificationMethodName)
                        subscription.PostNotify(notificationData, RestClient.JsonSettings);
                }
            }
        }
        else if (_requests.TryRemove(message.Id, out TaskCompletionSource<JsonElement>? tcs))
        {
            if (message.Result is JsonElement jsonElement)
                tcs.SetResult(jsonElement);
            else if (message.Error is not null)
                tcs.SetException(new TonStreamException(message.Error.Value));
            else
                tcs.SetException(new TonStreamException("Invalid JSON-RPC response"));
        }
    }
    private async Task ReadLoop()
    {
        ClientWebSocket client = _client!;
        byte[] buffer = new byte[8192];
        StringBuilder data = new();

        while (!_isDisposed && client.State == WebSocketState.Open)
        {
            try
            {
                WebSocketReceiveResult result = await client.ReceiveAsync(
                    buffer,
                    _cts.Token
                ).ConfigureAwait(false);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await client.CloseAsync(
                        result.CloseStatus ?? WebSocketCloseStatus.NormalClosure,
                        result.CloseStatusDescription,
                        _cts.Token
                    ).ConfigureAwait(false);

                    throw new WebSocketException("WebSocket connection is closed by remote party.");
                }

                data.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));

                if (!result.EndOfMessage)
                    continue;

                OnRpcResponse(JsonSerializer.Deserialize<JsonRpcMessage>(data.ToString()));
            }
            catch (Exception e)
            {
                /*if (e is WebSocketException && client.State != WebSocketState.Open)
                    RaiseDisconnect();*/

                OnError(e);
            }

            data.Clear();
        }
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    public async ValueTask DisposeAsync()
    {
        try
        {
            await CloseAsync().ConfigureAwait(false);
        }
        catch { }

        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        if (disposing)
        {
            //_responseAction.Complete();
            _cts.Cancel();
            _cts.Dispose();
            _client?.Dispose();
            //RaiseDisconnect();
        }
    }
}