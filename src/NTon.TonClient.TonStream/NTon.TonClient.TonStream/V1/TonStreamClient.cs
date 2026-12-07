namespace NTon.TonClient.TonStream.V1;

public partial class TonStreamClient : ITonClient
{
    /// <inheritdoc cref="RestClient.Version" path="/summary"/>
    public const int Version = 1;
    public TonStreamWebSocketClient Streaming { get; }

    private readonly RestClient _restClient;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="TonStreamClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(int, NetworkType, string?)"/>
    public TonStreamClient(NetworkType networkType, string? apiKey = null)
        : this(new RestClient(Version, networkType, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonStreamClient"/> class.
    /// </summary>
    /// <inheritdoc cref="TonStreamClient(HttpMessageHandler, Uri, string?)"/>
    public TonStreamClient(Uri server, string? apiKey = null)
        : this(new RestClient(Version, server, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonStreamClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, int, Uri, string?)"/>
    public TonStreamClient(HttpMessageHandler httpMessageHandler, Uri server, string? apiKey = null)
        : this(new RestClient(httpMessageHandler, Version, server, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonStreamClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, int, NetworkType, string?)"/>
    public TonStreamClient(HttpMessageHandler httpMessageHandler, NetworkType networkType, string? apiKey = null)
        : this(new RestClient(httpMessageHandler, Version, networkType, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonStreamClient"/> class.
    /// </summary>
    /// <param name="restClient">The REST API client.</param>
    private TonStreamClient(RestClient restClient)
    {
        _restClient = restClient;
        Streaming = new TonStreamWebSocketClient(_restClient);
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

        if (disposing)
            _restClient.Dispose();
    }
}