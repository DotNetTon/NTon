using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using NTon.TonClient.JsonRpc;
using NTon.TonClient.TonConsole.Tests.Mocks;

namespace NTon.TonClient.TonConsole.Tests.WebSocketClient;

public abstract class WebSocketBaseTest : IDisposable
{
    protected TonApiWebSocketClientMock Client { get; set; }
    protected WebSocket? ServerWebSocket { get; set; }
    protected Exception? Exception { get; private set; }

    private readonly IPEndPoint _endPoint = new(
        IPAddress.Loopback,
        RandomNumberGenerator.GetInt32(10000, 50000)
    );
    private readonly Uri _uri;
    private readonly TcpListener _tcpListener;
    private readonly byte[] _buffer = new byte[4096];
    private string? _apiKey = "ApiKey";
    private bool _isDisposed;
    public WebSocketBaseTest()
    {
        _uri = new UriBuilder
        {
            Scheme = "ws",
            Host = _endPoint.Address.ToString(),
            Port = _endPoint.Port
        }.Uri;
        _tcpListener = new(_endPoint);
        _tcpListener.Start();
        Client = new(_uri, _apiKey);
        Client.OnError += x => Exception = x;
    }
    protected async Task Connect(bool hasApiKey)
    {
        if (hasApiKey)
        {
            Assert.NotNull(_apiKey);
        }
        else
        {
            _apiKey = null;
            Client = new(_uri, _apiKey);
        }

        Assert.False(Client.IsConnected);

        Task connectTask = Client.ConnectAsync();

        await AcceptConnection(hasApiKey).ConfigureAwait(false);
        await connectTask.ConfigureAwait(false);

        Assert.True(Client.IsConnected);
        Assert.Null(Exception);
    }
    protected async Task AcceptConnection(bool hasApiKey)
    {
        TcpClient client = await _tcpListener.AcceptTcpClientAsync().ConfigureAwait(false);
        NetworkStream stream = client.GetStream();
        int read = await stream.ReadAsync(_buffer).ConfigureAwait(false);
        string[] headers = Encoding.UTF8.GetString(_buffer, 0, read).Split("\r\n");
        string? keyHeader = headers.FirstOrDefault(x => x.StartsWith("Sec-WebSocket-Key"));
        string? authHeader = headers.FirstOrDefault(x => x.StartsWith("Authorization"));

        Assert.NotNull(keyHeader);

        if (hasApiKey)
            Assert.Equal($"Authorization: Bearer {_apiKey}", authHeader);
        else
            Assert.Null(authHeader);

        const string eol = "\r\n";
        string response = "HTTP/1.1 101 Switching Protocols" + eol +
            "Connection: Upgrade" + eol +
            "Upgrade: websocket" + eol +
            "Sec-WebSocket-Accept: " + Convert.ToBase64String(
                SHA1.HashData(Encoding.UTF8.GetBytes(
                     string.Concat(keyHeader.AsSpan(19), "258EAFA5-E914-47DA-95CA-C5AB0DC85B11")
                 )
             )) + eol + eol;

        await stream.WriteAsync(Encoding.UTF8.GetBytes(response)).ConfigureAwait(false);

        ServerWebSocket = WebSocket.CreateFromStream(stream, new WebSocketCreationOptions
        {
            IsServer = true
        });
    }
    protected async Task<JsonRpcMessage> ReadRequest()
    {
        WebSocketReceiveResult result = await ServerWebSocket!.ReceiveAsync(_buffer, CancellationToken.None);

        if (result.Count == 0)
            return default;

        string json = Encoding.UTF8.GetString(_buffer, 0, result.Count);
        JsonRpcMessage request = JsonSerializer.Deserialize<JsonRpcMessage>(json);

        return request;
    }
    protected async Task WriteResponse(string json, bool endOfMessage = true)
    {
        await ServerWebSocket!.SendAsync(
            Encoding.UTF8.GetBytes(json),
            WebSocketMessageType.Text,
            endOfMessage,
            CancellationToken.None
        );
    }
    protected async Task WriteResponse(JsonRpcMessage message, bool endOfMessage = true)
    {
        await ServerWebSocket!.SendAsync(
            Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message)),
            WebSocketMessageType.Text,
            endOfMessage,
            CancellationToken.None
        );
    }
    protected Task CloseRemoteConnection()
    {
        return ServerWebSocket!.CloseAsync(
            WebSocketCloseStatus.NormalClosure,
            string.Empty,
            CancellationToken.None
        );
    }
    protected static void AssertJsonRpcRequest(JsonRpcMessage a, JsonRpcMessage b)
    {
        Assert.Equal(a.Id, b.Id);
        Assert.Equal(a.JsonRpc, b.JsonRpc);
        Assert.Equal(a.Method, b.Method);
        Assert.Equal(JsonSerializer.Serialize(a.Params), JsonSerializer.Serialize(b.Params));
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        _tcpListener.Stop();
        _tcpListener.Dispose();
    }
    ~WebSocketBaseTest() => Dispose(false);
}