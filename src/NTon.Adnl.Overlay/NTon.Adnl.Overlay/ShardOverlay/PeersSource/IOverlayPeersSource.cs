using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Overlay.TL;

namespace NTon.Adnl.Overlay;

public interface IOverlayPeersSource
{
    bool TryGetNextPeer([NotNullWhen(true)] out IOverlayNode? overlayNode);
    ValueTask Init();
    ValueTask DiscoverPeers();
    void PostNodes(IOverlayNodes overlayNodes);
}