using NTon.Adnl.Connections.Quic;
using NTon.Adnl.Overlay.TL;
using NTon.TL;

namespace NTon.Adnl.Overlay;

public interface IOverlayPeer : IAdnlQuicClient
{
    OverlayNodeV1? OverlayNodeV1 { get; }
    OverlayNodeV2? OverlayNodeV2 { get; }
    BroadcastStats SimpleBroadcastStats { get; }
    BroadcastStats FecBroadcastStats { get; }
    Task<OverlayNodesV1> GetRandomPeersV1(CancellationToken cancellationToken = default);
    Task<OverlayNodesV1> GetRandomPeersV1(GetRandomPeersV1 request, CancellationToken cancellationToken = default);
    Task<OverlayNodesV2> GetRandomPeersV2(CancellationToken cancellationToken = default);
    Task<OverlayNodesV2> GetRandomPeersV2(GetRandomPeersV2 request, CancellationToken cancellationToken = default);
    Task SendBroadcast(IOverlayBroadcast broadcast, CancellationToken cancellationToken = default);
    Task<T> ExecuteOverlayQuery<T>(ITLSchema queryData, CancellationToken cancellationToken = default)
        where T : IDeserializableTLSchema;
}