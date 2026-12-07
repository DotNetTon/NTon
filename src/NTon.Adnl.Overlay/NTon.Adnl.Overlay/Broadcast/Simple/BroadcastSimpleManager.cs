using System.Buffers;
using System.Threading.Channels;
using NTon.Adnl.Overlay.TL;
using NTon.Crypto.Ed25519;
using NTon.Logging;

namespace NTon.Adnl.Overlay;

public class BroadcastSimpleManager : IDisposable
{
    public int BroadcastsCount => _receivers.Count;
    public delegate void BroadcastReceived(BroadcastSimpleReceiver broadcastReceiver);
    public event BroadcastReceived OnBroadcastReceived = delegate { };

    private readonly ILogger? _logger;
    private readonly IShardOverlay _overlay;
    private readonly BroadcastSimpleReceiverCollection _receivers;
    private readonly CancellationTokenSource? _cts;
    private readonly Channel<BroadcastSimple>? _propagateChannel;
    private readonly System.Timers.Timer _cleanupTimer;
    private bool _isDisposed;
    public BroadcastSimpleManager(IShardOverlay overlay, ILoggerFactory? loggerFactory = null)
    {
        _logger = loggerFactory?.CreateLogger(nameof(BroadcastSimpleManager));
        _overlay = overlay;
        _receivers = new(overlay);
        _cleanupTimer = new(TimeSpan.FromSeconds(10));
        _cleanupTimer.Elapsed += (_, _) => _receivers.RemoveExpired();
        _cleanupTimer.Start();

        if (overlay.Config.PropagateSimpleBroadcasts)
        {
            _cts = new();
            _propagateChannel = Channel.CreateUnbounded<BroadcastSimple>(new()
            {
                AllowSynchronousContinuations = false,
                SingleWriter = false,
                SingleReader = true
            });
            _ = Task.Run(PropagateWorker);
        }
    }
    internal void PostBroadcast(BroadcastSimple broadcast, IOverlayPeer sender)
    {
        int dataSize = broadcast.GetDataSize();

        if (dataSize > 0 && !broadcast.IsOutdated)
        {
            Hash dataHash = broadcast.GetDataHash();

            try
            {
                if (_receivers.GetOrAdd(dataHash, broadcast, out BroadcastSimpleReceiver broadcastReceiver))
                {
                    _ = Task.Factory.StartNew(() => ProcessReceivedBroadcast(broadcastReceiver));
                    sender.SimpleBroadcastStats.Notify();

                    if (_propagateChannel is not null && dataSize <= BroadcastSimple.MaxDataSize)
                    {
                        broadcast.Sender = sender.PublicKey;

                        if (!_propagateChannel.Writer.TryWrite(broadcast))
                            _logger?.Warn("Broadcast not propagated.");
                    }
                }
            }
#if DEBUG
            catch (BroadcastException e) { _logger?.Debug(e.Message); }
            catch (Ed25519Exception e) { _logger?.Debug(e.Message); }
#else
                catch (BroadcastException) { }
                catch (Ed25519Exception) { }
#endif
            catch (Exception e)
            {
                _logger?.Error(nameof(PostBroadcast), e);
            }
        }
    }
    private void ProcessReceivedBroadcast(BroadcastSimpleReceiver broadcastReceiver)
    {
        try
        {
            OnBroadcastReceived(broadcastReceiver);
        }
        catch (Exception e)
        {
            _logger?.Error(nameof(ProcessReceivedBroadcast), e);
        }
    }
    private async Task PropagateWorker()
    {
        ChannelReader<BroadcastSimple> reader = _propagateChannel!.Reader;
        ArrayPool<IOverlayPeer> arrayPool = ArrayPool<IOverlayPeer>.Shared;
        CancellationToken cancellationToken = _cts!.Token;

        while (!_isDisposed)
        {
            if (!await reader.WaitToReadAsync(CancellationToken.None).ConfigureAwait(false))
                continue;

            while (reader.TryRead(out BroadcastSimple? broadcast))
            {
                int fanout = _overlay.GetBroadcastFanout();
                IOverlayPeer[] neighbors = arrayPool.Rent(fanout);

                try
                {
                    int neighborsCount = _overlay.GetNeighbors(
                        neighbors.AsSpan(0, fanout),
                        broadcast.Sender!
                    );

                    for (int i = 0; i < neighborsCount; i++)
                    {
                        IOverlayPeer client = neighbors[i];

                        try
                        {
                            await client.SendBroadcast(broadcast, cancellationToken).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException) { }
                        catch (ObjectDisposedException) { }
                        catch (Exception e)
                        {
                            _logger?.Error(nameof(PropagateWorker), e);
                        }
                    }
                }
                catch (Exception e)
                {
                    _logger?.Error(nameof(PropagateWorker), e);
                }
                finally
                {
                    arrayPool.Return(neighbors);
                }
            }
        }
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _propagateChannel?.Writer.Complete();

            if (_cts is not null)
            {
                _cts.Cancel();
                _cts.Dispose();
            }

            _cleanupTimer.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}