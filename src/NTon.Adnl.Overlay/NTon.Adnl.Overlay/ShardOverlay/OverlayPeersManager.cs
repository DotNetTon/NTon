using NTon.Adnl.DHT;
using NTon.Adnl.Overlay.TL;
using NTon.Crypto.Ed25519;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Overlay;

public class OverlayPeersManager<TClient>(
    IShardOverlay<TClient> overlay,
    IOverlayPeersSource peersSource,
    ILogger? logger = null
) : IAsyncDisposable
    where TClient : IOverlayPeer
{
    public int MaxNodes { get; set; } = 30;
    private readonly CancellationTokenSource _cts = new();
    private Task? _lookupTask;
    private bool _isDisposed;
    public void StartLookup()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        _lookupTask ??= LookupLoop();
    }
    private async Task LookupLoop()
    {
        await peersSource.Init().ConfigureAwait(false);

        while (!_isDisposed)
        {
            try
            {
                while (overlay.Clients.Count < MaxNodes)
                {
                    if (peersSource.TryGetNextPeer(out IOverlayNode? overlayNode))
                    {
                        Hash adnlAddress = overlayNode.Id.GetHash();

                        try
                        {
                            await overlay.ConnectTo(overlayNode).ConfigureAwait(false);
                        }
                        catch (Exception e) when(
                            e is Ed25519Exception or ArgumentException or OperationCanceledException or DhtException
                        )
                        {
#if DEBUG
                            logger?.Debug(
                                $"Connecting to node '{adnlAddress.ToString(BytesEncoding.Base64)}' failed. " +
                                $"Reason: {e.Message}."
                            );
#endif
                        }
                        catch (Exception e)
                        {
                            logger?.Error(
                                $"{nameof(LookupLoop)}|{adnlAddress.ToString(BytesEncoding.Base64)}",
                                e
                            );
                        }
                    }
                    else
                    {
                        await Task.Delay(10000, _cts.Token).ConfigureAwait(false);
                        await peersSource.DiscoverPeers().ConfigureAwait(false);
                    }
                }

                if (overlay.Clients.Count > 0)
                    StoreNodesToDht();

                await Task.Delay(60000, _cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                logger?.Error(nameof(LookupLoop), e);
            }
        }
    }
    private void StoreNodesToDht()
    {
        List<OverlayNodeV1> nodes = overlay.Clients.Values
            .Select(x => x.OverlayNodeV1)
            .Where(x => x is not null)
            .Take(OverlayNodesV1.MaxNodesCount).ToList()!;

        if (nodes.Count <= 0)
            return;

        if (!overlay.DhtServer.StoreOverlayNodes(nodes, overlay.OverlayId, overlay.Config.PropagateNodesList))
        {
            logger?.Info("Failed to add overlay nodes to DHT database.");
        }
#if DEBUG
        else
        {
            logger?.Trace($"Added '{nodes.Count}' overlay nodes to DHT database.");
        }
#endif
    }
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            await _cts.CancelAsync().ConfigureAwait(false);

            if (_lookupTask is not null)
                await _lookupTask.ConfigureAwait(false);

            _cts.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}