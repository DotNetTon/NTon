using NTon.Adnl.Connections.Udp;
using NTon.Adnl.DHT.TL;
using NTon.Logging;

namespace NTon.Adnl.DHT;

public class DhtClientPingManager : IAsyncDisposable
{
    private readonly ILogger? _logger;
    private readonly IAdnlUdpServer<DhtClient> _dhtServer;
    private readonly TimeSpan _pingTimeout;
    private readonly PeriodicTimer _pingTimer;
    private readonly Func<Task<DhtPong>, object?, Task> _continuation;
    private readonly Task _pingLoopTask;
    private bool _isDisposed;
    public DhtClientPingManager(
        IAdnlUdpServer<DhtClient> dhtServer,
        TimeSpan pingInterval,
        TimeSpan pingTimeout,
        ILogger? logger = null
    )
    {
        _logger = logger;
        _dhtServer = dhtServer;
        _pingTimeout = pingTimeout;
        _pingTimer = new(pingInterval + pingTimeout);
        _continuation = OnPingComplete;
        _pingLoopTask = PingLoop();
    }
    private async Task PingLoop()
    {
        while (await _pingTimer.WaitForNextTickAsync())
            await PingAction().ConfigureAwait(false);
    }
    private async Task PingAction()
    {
        DateTimeOffset window = DateTimeOffset.UtcNow.AddMinutes(-10);
        DhtPing request = DhtPing.CreateRandom();
        TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        using CancellationTokenSource cts = new(_pingTimeout);
        await using (cts.Token.UnsafeRegister(CancellationCallback, tcs))
        {
            foreach (DhtClient client in _dhtServer.Clients.Values)
            {
                if (client.LastReceiveTime > window)
                    continue;

                _ = client
                    .Ping(request, cts.Token)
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
    private async Task OnPingComplete(Task<DhtPong> task, object? state)
    {
        if (state is DhtClient client)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                client.Dispose();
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