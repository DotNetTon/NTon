using NTon.Adnl.Connections.Quic;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.DHT;
using NTon.Adnl.Overlay;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;

namespace NTon.TonNode;

public class TonNodeOverlay(
    PubOverlay overlayId,
    ShardOverlayConfig config,
    AdnlQuicServer adnlQuicServer,
    IDhtServer dhtServer,
    ILoggerFactory? loggerFactory = null
) : ShardOverlay<ITonNodeClient>(overlayId, config, adnlQuicServer, dhtServer, loggerFactory)
{
    protected override TonNodeClient ClientFactory(IMsQuicConnection connection, ILoggerFactory? loggerFactory = null)
        => new(this, connection, loggerFactory);
    public override async Task<ITonNodeClient> ConnectTo(
        IPubCipherKey publicKey,
        QuicAddress quicAddress,
        CancellationToken cancellationToken = default
    )
    {
        ITonNodeClient client = await base.ConnectTo(
            publicKey,
            quicAddress,
            cancellationToken
        ).ConfigureAwait(false);

        await client.GetCapabilities(cancellationToken).ConfigureAwait(false);

        return client;
    }
}