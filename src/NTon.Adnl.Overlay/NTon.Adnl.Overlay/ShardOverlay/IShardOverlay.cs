using System.Collections.Frozen;
using NTon.Adnl.DHT;
using NTon.Adnl.Overlay.TL;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay;

public interface IShardOverlay : IAsyncDisposable
{
    PubOverlay OverlayId { get; }
    IDhtServer DhtServer { get; }
    OverlayNodeV1 NodeV1 { get; }
    OverlayNodeV2 NodeV2 { get; }
    IOverlayPrivacyRules PrivacyRules { get; }
    ShardOverlayConfig Config { get; }
    BroadcastSimpleManager SimpleBroadcasts { get; }
    BroadcastFecManager FecBroadcasts { get; }
    OverlayNodesV1 GetRandomPeersV1(int limit = OverlayNodesV1.MaxNodesCount);
    OverlayNodesV2 GetRandomPeersV2(int limit = OverlayNodesV1.MaxNodesCount);
    int GetNeighbors(Span<IOverlayPeer> destination, IPublicKey excludePublicKey);
    int GetBroadcastFanout();
}
public interface IShardOverlay<TClient> : IShardOverlay
    where TClient : IOverlayPeer
{
    FrozenDictionary<Hash, TClient> Clients { get; }
    OverlayPeerPingManager<TClient> PingManager { get; }
    Task<TClient> ConnectTo(IOverlayNode overlayNode, CancellationToken cancellationToken = default);
    Task<TClient> ConnectTo(AdnlNode overlayNode, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="publicKey">The public key of the peer.</param>
    /// <param name="quicAddress">The QUIC address of the peer.</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TClient> ConnectTo(
        IPubCipherKey publicKey,
        QuicAddress quicAddress,
        CancellationToken cancellationToken = default
    );
}