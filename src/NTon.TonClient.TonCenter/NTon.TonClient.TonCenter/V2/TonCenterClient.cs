namespace NTon.TonClient.TonCenter.V2;

public partial class TonCenterClient : ITonCenterClient
{
    public static int Version => 2;

    private readonly RestClient _restClient;
    private bool _isDisposed;

    /// <inheritdoc cref="TonCenterClient(RestClient)"/>
    public TonCenterClient(string? apiKey = null) : this(new RestClient(Version, NetworkType.Main, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonCenterClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(int, NetworkType, string?)"/>
    public TonCenterClient(NetworkType networkType, string? apiKey = null)
        : this(new RestClient(Version, networkType, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonCenterClient"/> class.
    /// </summary>
    /// <inheritdoc cref="TonCenterClient(HttpMessageHandler, Uri, string?)"/>
    public TonCenterClient(Uri server, string? apiKey = null) : this(new RestClient(server, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonCenterClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, int, Uri, string?)"/>
    public TonCenterClient(HttpMessageHandler httpMessageHandler, Uri server, string? apiKey = null)
        : this(new RestClient(httpMessageHandler, server, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonCenterClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, int, NetworkType, string?)"/>
    public TonCenterClient(HttpMessageHandler httpMessageHandler, NetworkType networkType, string? apiKey = null)
        : this(new RestClient(httpMessageHandler, Version, networkType, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonCenterClient"/> class.
    /// </summary>
    /// <param name="restClient">The REST API client.</param>
    private TonCenterClient(RestClient restClient) => _restClient = restClient;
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