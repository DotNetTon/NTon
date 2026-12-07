using System.Net;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.DHT;
using NTon.Adnl.Http.TL;
using NTon.Adnl.TL;
using NTon.DNS;
using NTon.Logging;
using NTon.TonClient;

namespace NTon.Adnl.Http;

public class AdnlHttpServer(
    TonHttpClientConfig config,
    IDhtServer dhtServer,
    ILoggerFactory? loggerFactory = null
) : AdnlUdpServer<AdnlHttpClient>(config, loggerFactory)
{
    public DnsCache DnsCache { get; private set; } = null!;
    public HttpProxyCapabilities Capabilities { get; } = new() { Capabilities = 1 };
    public ITonClient TonClient { get; } = config.TonClient;
    public IDhtServer DhtServer { get; } = dhtServer;

    private readonly ILoggerFactory? _loggerFactory = loggerFactory;
    public override async Task<bool> Start()
    {
        if (await base.Start().ConfigureAwait(false))
        {
            await DhtServer.Start().ConfigureAwait(false);
            TonDnsResolver resolver = await TonDnsResolver.InitRootResolver(config.TonClient);

            DnsCache = new(resolver, _loggerFactory);

            return true;
        }

        return false;
    }
    protected override AdnlHttpClient ClientFactory(
        IAdnlNode peerNode,
        IPEndPoint remoteEndPoint,
        AdnlClientType clientType
    ) => new(this, peerNode, remoteEndPoint, clientType);
}