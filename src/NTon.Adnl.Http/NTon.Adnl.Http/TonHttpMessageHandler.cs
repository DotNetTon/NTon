using NTon.Adnl.DHT;
using NTon.Adnl.TL;
using NTon.DNS.TLB;
using NTon.Logging;

namespace NTon.Adnl.Http;

public class TonHttpMessageHandler(AdnlHttpServer server) : HttpMessageHandler
{
    public AdnlHttpServer HttpServer { get; } = server;
    public TonHttpMessageHandler(
        TonHttpClientConfig config,
        IDhtServer dhtServer,
        ILoggerFactory? loggerFactory = null
    ) : this(new AdnlHttpServer(config, dhtServer, loggerFactory)) { }
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (request.RequestUri is null)
            throw new ArgumentException("The request URI cannot be null.", nameof(request));

        DnsAdnlAddress adnlAddress = await HttpServer.DnsCache.FindAsync(
            request.RequestUri.Host,
            cancellationToken
        ).ConfigureAwait(false);
        AdnlNode adnlNode = await HttpServer.DhtServer.FindAdnlAddress(
            adnlAddress.AdnlAddress,
            new FindValueParams { UseDataBase = true },
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        if (
            !HttpServer.Clients.TryGetValue(adnlNode.Id.GetHash(), out AdnlHttpClient? client) ||
            client.Capabilities is null
        )
        {
            client = HttpServer.GetOrAddClient(adnlNode);
            await client.GetCapabilities().ConfigureAwait(false);
        }

        HttpResponseMessage response = await client.SendHttpRequestAsync(
            request,
            cancellationToken
        ).ConfigureAwait(false);

        return response;
    }
}