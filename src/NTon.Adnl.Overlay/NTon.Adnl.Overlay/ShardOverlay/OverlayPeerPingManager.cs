using NTon.Adnl.Overlay.TL;
using NTon.Logging;

namespace NTon.Adnl.Overlay;

public class OverlayPeerPingManager<TClient> : IAsyncDisposable
    where TClient : IOverlayPeer
{
    public delegate void NodesReceived(OverlayNodesV1 overlayNodes);
    public event NodesReceived OnNodesReceived = delegate { };
    private readonly ILogger? _logger;
    private readonly IShardOverlay<TClient> _overlay;
    private readonly TimeSpan _pingTimeout;
    private readonly PeriodicTimer _pingTimer;
    private readonly Func<Task<OverlayNodesV1>, object?, Task> _continuation;
    private readonly Task _pingLoopTask;
    private bool _isDisposed;
    public OverlayPeerPingManager(IShardOverlay<TClient> overlay, ILoggerFactory? loggerFactory = null)
        : this(overlay, overlay.Config.PingInterval, overlay.Config.PingTimeout, loggerFactory) { }
    public OverlayPeerPingManager(
        IShardOverlay<TClient> overlay,
        TimeSpan pingInterval,
        TimeSpan pingTimeout,
        ILoggerFactory? loggerFactory = null
    )
    {
        _logger = loggerFactory?.CreateLogger(nameof(BroadcastFecManager));
        _overlay = overlay;
        _pingTimeout = pingTimeout;
        _pingTimer = new(pingInterval + pingTimeout);
        _continuation = OnPingComplete;
        _pingLoopTask = PingLoop();
    }
    private async Task PingLoop()
    {
        while (await _pingTimer.WaitForNextTickAsync())
            await PingAll().ConfigureAwait(false);
    }
    public async Task PingAll()
    {
        if (_overlay.Clients.Count == 0)
            return;

        int window = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() - IOverlayNode.MaxTTL;
        GetRandomPeersV1 request = new() { Peers = _overlay.GetRandomPeersV1() };
        TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        using CancellationTokenSource cts = new(_pingTimeout);
        await using (cts.Token.UnsafeRegister(CancellationCallback, tcs))
        {
            foreach (TClient client in _overlay.Clients.Values)
            {
                OverlayNodeV1? node = client.OverlayNodeV1;

                if (node?.Version > window)
                    continue;

                _ = client
                    .GetRandomPeersV1(request, cts.Token)
                    .ContinueWith(_continuation, client, CancellationToken.None);
            }

            await tcs.Task.ConfigureAwait(false);
        }
    }
    private static void CancellationCallback(object? state)
    {
        if (state is not TaskCompletionSource tcs)
            return;

        tcs.TrySetResult();
    }
    private async Task OnPingComplete(Task<OverlayNodesV1> task, object? state)
    {
        if (state is IOverlayPeer client)
        {
            try
            {
                OverlayNodesV1 nodes = await task.ConfigureAwait(false);

                OnNodesReceived(nodes);
            }
            catch (OperationCanceledException)
            {
                await client.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception e)
            {
                _logger?.Error(nameof(OnPingComplete), e);
            }
        }
    }
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _pingTimer.Dispose();
            await _pingLoopTask.ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }
}