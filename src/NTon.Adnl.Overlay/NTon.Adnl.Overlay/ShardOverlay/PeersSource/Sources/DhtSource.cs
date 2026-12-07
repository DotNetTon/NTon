using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.DHT;
using NTon.Adnl.Overlay.TL;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Overlay;

public class DhtSource<TClient>(IShardOverlay<TClient> overlay, ILogger? logger = null) :
    IOverlayPeersSource, IDisposable
    where TClient : IOverlayPeer
{
    private readonly Lock _syncRoot = new();
    private readonly CancellationTokenSource _cts = new();
    private readonly Queue<IOverlayNode> _nodesQueue = new();
    private readonly HashSet<Hash> _usedNodes = [];
    private bool _isDisposed;
    public bool TryGetNextPeer([NotNullWhen(true)] out IOverlayNode? overlayNode)
        => _nodesQueue.TryDequeue(out overlayNode);
    public async ValueTask Init()
    {
        if (_nodesQueue.Count == 0)
            await DhtLookup().ConfigureAwait(false);

        if (_nodesQueue.Count == 0)
            await DhtLookup(false).ConfigureAwait(false);
    }
    public ValueTask DiscoverPeers() => DhtLookup(false);
    public void PostNodes(IOverlayNodes overlayNodes)
    {
        int window = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() - IOverlayNode.MaxTTL;

#if DEBUG
        logger?.Debug($"Received '{overlayNodes.List.Count}' nodes.");
#endif

        lock (_syncRoot)
        {
            for (int i = 0, count = overlayNodes.List.Count; i < count; i++)
            {
                IOverlayNode overlayNode = overlayNodes.List[i];
                Hash clientKey = overlayNode.Id.GetHash();

                if (
                    overlayNode.Version > window && // allow actual version
                    !overlayNode.Id.Equals(overlay.NodeV1.Id) && // not himself
                    !overlay.Clients.ContainsKey(clientKey) && // not connected yet
                    Enqueue(overlayNode)
                )
                {
#if DEBUG
                    logger?.Debug(
                        $"Node '{clientKey.ToString(BytesEncoding.Base64)}' added to pool."
                    );
#endif
                }
            }
        }

#if DEBUG
        logger?.Debug($"Pool size is '{_nodesQueue.Count}' nodes. Used nodes: {_usedNodes.Count}.");
#endif
    }
    private async ValueTask DhtLookup(bool useDataBase = true)
    {
        await overlay.PingManager.PingAll().ConfigureAwait(false);

        if (_nodesQueue.Count == 0)
        {
            try
            {
                IOverlayNodes result = await overlay.DhtServer.FindOverlayNodes(
                    overlay.OverlayId,
                    new FindValueParams { UseDataBase = useDataBase },
                    cancellationToken: _cts.Token
                ).ConfigureAwait(false);

                PostNodes(result);
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                logger?.Error(nameof(DhtLookup), e);
            }
        }
    }
    private bool Enqueue(IOverlayNode overlayNode)
    {
        Hash clientKey = overlayNode.Id.GetHash();

        if (!_usedNodes.Add(clientKey))
            return false;

        _nodesQueue.Enqueue(overlayNode);

        return true;
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _cts.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}