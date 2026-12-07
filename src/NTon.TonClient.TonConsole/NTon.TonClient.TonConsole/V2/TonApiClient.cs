namespace NTon.TonClient.TonConsole.V2;

public partial class TonApiClient : ITonClient
{
    /// <inheritdoc cref="RestClient.Version" path="/summary"/>
    public const int Version = 2;

    /// <inheritdoc cref="AccountsApiInterface"/>
    public AccountsApiInterface Accounts { get; }

    /// <inheritdoc cref="NftApiInterface"/>
    public NftApiInterface Nft { get; }

    /// <inheritdoc cref="JettonsApiInterface"/>
    public JettonsApiInterface Jettons { get; }

    /// <inheritdoc cref="DnsApiInterface"/>
    public DnsApiInterface Dns { get; }

    /// <inheritdoc cref="WalletApiInterface"/>
    public WalletApiInterface Wallet { get; }

    /// <inheritdoc cref="RatesApiInterface"/>
    public RatesApiInterface Rates { get; }

    /// <inheritdoc cref="StakingApiInterface"/>
    public StakingApiInterface Staking { get; }

    /// <inheritdoc cref="TracesApiInterface"/>
    public TracesApiInterface Traces { get; }

    /// <inheritdoc cref="EventsApiInterface"/>
    public EventsApiInterface Events { get; }

    /// <inheritdoc cref="StorageApiInterface"/>
    public StorageApiInterface Storage { get; }

    /// <inheritdoc cref="ConnectApiInterface"/>
    public ConnectApiInterface Connect { get; }

    /// <inheritdoc cref="GaslessApiInterface"/>
    public GaslessApiInterface Gasless { get; }

    /// <inheritdoc cref="MultisigApiInterface"/>
    public MultisigApiInterface Multisig { get; }

    /// <inheritdoc cref="BlockchainApiInterface"/>
    public BlockchainApiInterface Blockchain { get; }

    /// <inheritdoc cref="LiteServerApiInterface"/>
    public LiteServerApiInterface LiteServer { get; }

    /// <inheritdoc cref="EmulationApiInterface"/>
    public EmulationApiInterface Emulation { get; }

    /// <inheritdoc cref="InscriptionsApiInterface"/>
    public InscriptionsApiInterface Inscriptions { get; }

    /// <inheritdoc cref="UtilitiesApiInterface"/>
    public UtilitiesApiInterface Utilities { get; }

    /// <inheritdoc cref="ExtraCurrencyApiInterface"/>
    public ExtraCurrencyApiInterface ExtraCurrency { get; }
    public TonApiWebSocketClient Streaming { get; }

    private readonly RestClient _restClient;
    private bool _isDisposed;
    public TonApiClient(string? apiKey = null)
        : this(new RestClient(Version, NetworkType.Main, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonApiClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(int, NetworkType, string?)"/>
    public TonApiClient(NetworkType networkType, string? apiKey = null)
        : this(new RestClient(Version, networkType, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonApiClient"/> class.
    /// </summary>
    /// <inheritdoc cref="TonApiClient(HttpMessageHandler, Uri, string?)"/>
    public TonApiClient(Uri server, string? apiKey = null)
        : this(new RestClient(Version, server, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonApiClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, int, Uri, string?)"/>
    public TonApiClient(HttpMessageHandler httpMessageHandler, Uri server, string? apiKey = null)
        : this(new RestClient(httpMessageHandler, Version, server, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonApiClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, int, NetworkType, string?)"/>
    public TonApiClient(HttpMessageHandler httpMessageHandler, NetworkType networkType, string? apiKey = null)
        : this(new RestClient(httpMessageHandler, Version, networkType, apiKey)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonApiClient"/> class.
    /// </summary>
    /// <param name="restClient">The REST API client.</param>
    private TonApiClient(RestClient restClient)
    {
        _restClient = restClient;
        Accounts = new(_restClient);
        Nft = new(_restClient);
        Jettons = new(_restClient);
        Dns = new(_restClient);
        Wallet = new(_restClient);
        Rates = new(_restClient);
        Staking = new(_restClient);
        Traces = new(_restClient);
        Events = new(_restClient);
        Storage = new(_restClient);
        Connect = new(_restClient);
        Gasless = new(_restClient);
        Multisig = new(_restClient);
        Blockchain = new(_restClient);
        LiteServer = new(_restClient);
        Emulation = new(_restClient);
        Inscriptions = new(_restClient);
        Utilities = new(_restClient);
        ExtraCurrency = new(_restClient);
        Streaming = new TonApiWebSocketClient(_restClient);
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