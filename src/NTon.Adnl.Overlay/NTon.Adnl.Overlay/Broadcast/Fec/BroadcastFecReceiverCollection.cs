using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.FEC;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Overlay;

public class BroadcastFecReceiverCollection :
    TransfersCollection<BroadcastFecReceiver, BroadcastFec>,
    IDisposable
{
    private readonly ILoggerFactory? _loggerFactory;
    private readonly IShardOverlay _overlay;
    private readonly bool _allowPropagate;
    private readonly System.Timers.Timer _cleanupTimer;
    private bool _isDisposed;
    public BroadcastFecReceiverCollection(IShardOverlay overlay, ILoggerFactory? loggerFactory = null)
    {
        _loggerFactory = loggerFactory;
        _overlay = overlay;
        _allowPropagate = overlay.Config.PropagateFecBroadcasts;
        _cleanupTimer = new(TimeSpan.FromSeconds(10));
        _cleanupTimer.Elapsed += (_, _) => RemoveExpired();
        _cleanupTimer.Start();
    }
    public override BroadcastFecReceiver ValueFactory(BroadcastFec broadcast)
    {
        if (broadcast.IsOutdated)
        {
            throw new BroadcastException(
                $"Broadcast '{broadcast.GetTransferId().ToString(BytesEncoding.Base64)}' is outdated."
            );
        }

        BroadcastCheckResult result = _overlay.PrivacyRules.CheckBroadcast(
            broadcast,
            _overlay.OverlayId
        );

        if (result == BroadcastCheckResult.Forbidden)
        {
            throw new BroadcastException(
                $"Broadcast '{broadcast.GetTransferId().ToString(BytesEncoding.Base64)}' " +
                $"forbidden by overlay rules."
            );
        }

        return new BroadcastFecReceiver(
            broadcast,
            result,
            GetNeighbors(broadcast.Sender!),
            _loggerFactory
        );
    }
    public override DateTime GetExpirationTime(BroadcastFecReceiver receiver)
    {
        DateTime date1 = receiver.StartTime.AddSeconds(IOverlayBroadcast.AcceptWindow);
        DateTime date2 = DateTimeOffset.FromUnixTimeSeconds(
            receiver.Date + IOverlayBroadcast.AcceptWindow
        ).UtcDateTime;

        return date1 > date2 ? date1 : date2;
    }
    private ArraySegment<IOverlayPeer> GetNeighbors(IPublicKey excludePublicKey)
    {
        if (_allowPropagate)
        {
            int fanout = _overlay.GetBroadcastFanout();
            IOverlayPeer[] neighbors = new IOverlayPeer[fanout];
            int neighborsCount = _overlay.GetNeighbors(neighbors, excludePublicKey);

            return new ArraySegment<IOverlayPeer>(neighbors, 0, neighborsCount);
        }

        return ArraySegment<IOverlayPeer>.Empty;
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _cleanupTimer.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}