using NTon.Adnl.DHT;
using NTon.Logging;
using NTon.TonClient;

namespace NTon.Adnl.Http;

public class TonHttpClient : HttpClient
{
    public ITonClient TonClient { get; }
    public IDhtServer DhtServer { get; }

    private readonly TonHttpMessageHandler _messageHandler;
    private TonHttpClient(TonHttpMessageHandler messageHandler) : base(messageHandler)
    {
        TonClient = messageHandler.HttpServer.TonClient;
        DhtServer = messageHandler.HttpServer.DhtServer;
        _messageHandler = messageHandler;
    }
    public Task Start() => _messageHandler.HttpServer.Start();
    public static TonHttpClient Create(
        TonHttpClientConfig httpConfig,
        DhtServerConfig dhtServerConfig,
        ILoggerFactory? loggerFactory = null
    )
    {
        DhtServer dhtServer = new(dhtServerConfig, loggerFactory);

        return Create(httpConfig, dhtServer, loggerFactory);
    }
    public static TonHttpClient Create(
        TonHttpClientConfig httpConfig,
        IDhtServer dhtServer,
        ILoggerFactory? loggerFactory = null
    )
    {
        TonHttpMessageHandler messageHandler = new(httpConfig, dhtServer, loggerFactory);
        TonHttpClient httpClient = new(messageHandler);

        return httpClient;
    }
}