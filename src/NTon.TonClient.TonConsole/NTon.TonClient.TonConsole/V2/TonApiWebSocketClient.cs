using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using NTon.TonClient.DataStreams;
using NTon.TonClient.JsonRpc;

namespace NTon.TonClient.TonConsole.V2;

public class TonApiWebSocketClient : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// The version of the TON API.
    /// </summary>
    public const int Version = 2;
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
    public TraceSubscription TraceSubscription { get; }
    public MempoolSubscription MempoolSubscription { get; }
    public event IDataStream.ErrorEvent OnError = delegate { };

    private readonly IStreamingSubscription[] _subscriptions;
    private readonly string? _apiKey;
    private readonly ConcurrentDictionary<JsonRpcId, TaskCompletionSource> _requests = [];
    private readonly CancellationTokenSource _cts = new();
    private ClientWebSocket? _client;
    private int _connecting;
    private long _rpcSequence;
    private bool _isDisposed;
    public TonApiWebSocketClient(Uri server, string? apiKey = null)
    {
        _apiKey = apiKey;
        EndPoint = server;
        BlockSubscription = new(this);
        AccountSubscription = new(this);
        TraceSubscription = new(this);
        MempoolSubscription = new(this);
        _subscriptions = [
            BlockSubscription,
            AccountSubscription,
            TraceSubscription,
            MempoolSubscription
        ];
    }
    public TonApiWebSocketClient(string? apiKey = null) : this(NetworkType.Main, apiKey) { }
    public TonApiWebSocketClient(NetworkType networkType, string? apiKey = null)
        : this(TonApiEndPoint.GetUri(Version, networkType, "wss", "websocket"), apiKey) { }
    internal TonApiWebSocketClient(RestClient restClient)
        : this(restClient.EndPoint, restClient.ApiKey)
    {
        UriBuilder builder = new(restClient.EndPoint) { Scheme = "wss" };
        builder.Path += "websocket";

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
        if (!_isDisposed)
        {
            if (Interlocked.CompareExchange(ref _connecting, 1, 0) == 1)
                throw new InvalidOperationException("The connection is connecting now.");

            try
            {
                await InternalConnectAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                Volatile.Write(ref _connecting, 0);
            }
        }
        else
        {
            throw new ObjectDisposedException(nameof(TonApiWebSocketClient));
        }
    }
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        if (!_isDisposed)
        {
            if (_client is null || _client.State != WebSocketState.Open)
                throw new InvalidOperationException("The websocket is not connected.");

            await _client.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                string.Empty,
                cancellationToken
            ).ConfigureAwait(false);
        }
        else
        {
            throw new ObjectDisposedException(nameof(TonApiWebSocketClient));
        }
    }
    protected virtual async Task AfterConnect()
    {
        for (int i = 0; i < _subscriptions.Length; i++)
        {
            IStreamingSubscription subscription = _subscriptions[i];

            if (subscription.Subscribed)
                await subscription.ReSubscribe().ConfigureAwait(false);
        }
    }
    private async Task InternalConnectAsync(CancellationToken cancellationToken)
    {
        _client?.Dispose();
        _client = new();
        _rpcSequence = 0;

        if (!string.IsNullOrEmpty(_apiKey))
            _client.Options.SetRequestHeader("Authorization", $"Bearer {_apiKey}");

        await _client.ConnectAsync(EndPoint, cancellationToken).ConfigureAwait(false);

        _ = Task.Factory.StartNew(ReadLoop, TaskCreationOptions.LongRunning);

        await AfterConnect().ConfigureAwait(false);
    }
    protected virtual async void RaiseDisconnect()
    {
        _client?.Dispose();

        if (!_requests.IsEmpty)
        {
            WebSocketException exception = new("The connection was disconnected.");

            foreach (TaskCompletionSource tcs in _requests.Values)
                tcs.TrySetException(exception);

            _requests.Clear();
        }

        for (int i = 0; i < _subscriptions.Length; i++)
            _subscriptions[i].OnDisconnect();

        if (!_isDisposed && CanReconnect)
        {
            try
            {
                if (Interlocked.CompareExchange(ref _connecting, 1, 0) == 1)
                    return;

                await Task.Delay(ReconnectTimeout, _cts.Token).ConfigureAwait(false);

                try
                {
                    await InternalConnectAsync(_cts.Token).ConfigureAwait(false);
                }
                finally
                {
                    Volatile.Write(ref _connecting, 0);
                }
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { /* Connecting or connected */ }
            catch (Exception ex)
            {
                RaiseDisconnect();
                OnError(ex);
            }
        }
    }

    /// <summary>
    /// Executes a JSON RPC request.
    /// </summary>
    /// <param name="method">A JSON RPC request method name.</param>
    /// <param name="params">A JSON RPC request parameters.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="TonApiException"/>
    /// <inheritdoc cref="ClientWebSocket.SendAsync(ArraySegment{byte}, WebSocketMessageType, bool, CancellationToken)" path="/exception"/>
    public async Task ExecuteRequest(
        string method,
        IEnumerable<object>? @params = null,
        CancellationToken cancellationToken = default
    )
    {
        if (!_isDisposed)
        {
            if (_client?.State != WebSocketState.Open)
                throw new InvalidOperationException("The websocket is not connected.");

            JsonRpcMessage request = new()
            {
                Id = Interlocked.Increment(ref _rpcSequence),
                JsonRpc = "2.0",
                Method = method,
                Params = @params
            };
            string json = JsonSerializer.Serialize(request);
            byte[] data = Encoding.UTF8.GetBytes(json);
            TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

            _requests.TryAdd(request.Id, tcs);

            await _client.SendAsync(data, WebSocketMessageType.Text, true, cancellationToken).ConfigureAwait(false);
            await tcs.Task.ConfigureAwait(false);
        }
        else
        {
            throw new ObjectDisposedException(nameof(TonApiWebSocketClient));
        }
    }
    protected virtual void OnRpcResponse(JsonRpcMessage response)
    {
        if (response.Id.HasValue)
        {
            if (_requests.TryRemove(response.Id, out TaskCompletionSource? tcs))
            {
                string? result = response.Result?.ToString();

                if (string.IsNullOrEmpty(result) || !result.StartsWith("success!"))
                    tcs.SetException(new TonApiException(result));
                else
                    tcs.SetResult();
            }
        }
        else if (response.Method is not null && response.Params is not null)
        {
            for (int i = 0; i < _subscriptions.Length; i++)
            {
                IStreamingSubscription subscription = _subscriptions[i];

                if (response.Method.Equals(subscription.NotifyName))
                    subscription.PostNotify((JsonElement)response.Params);
            }
        }
    }
    private async Task ReadLoop()
    {
        ClientWebSocket client = _client!;
        byte[] buffer = new byte[8192];
        string data = string.Empty;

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

                data = string.Concat(data, Encoding.UTF8.GetString(buffer, 0, result.Count));

                if (!result.EndOfMessage)
                    continue;

                OnRpcResponse(JsonSerializer.Deserialize<JsonRpcMessage>(data));
            }
            catch (Exception e)
            {
                if (e is WebSocketException && client.State != WebSocketState.Open)
                    RaiseDisconnect();

                OnError(e);
            }

            data = string.Empty;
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
            _cts.Cancel();
            _cts.Dispose();
            _client?.Dispose();
            RaiseDisconnect();
        }
    }
}