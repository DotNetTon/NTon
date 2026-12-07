using NTon.Adnl.Overlay.TL;
using NTon.FEC;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Overlay;

public class BroadcastSimpleReceiverCollection :
    TransfersCollection<BroadcastSimpleReceiver, BroadcastSimple>,
    IDisposable
{
    private readonly ILoggerFactory? _loggerFactory;
    private readonly IShardOverlay _overlay;
    private readonly System.Timers.Timer _cleanupTimer;
    private bool _isDisposed;
    public BroadcastSimpleReceiverCollection(IShardOverlay overlay, ILoggerFactory? loggerFactory = null)
    {
        _loggerFactory = loggerFactory;
        _overlay = overlay;
        _cleanupTimer = new(TimeSpan.FromSeconds(10));
        _cleanupTimer.Elapsed += (_, _) => RemoveExpired();
        _cleanupTimer.Start();
    }
    public override BroadcastSimpleReceiver ValueFactory(BroadcastSimple broadcast)
    {
        if (!broadcast.VerifySign())
        {
            throw new BroadcastException(
                $"Broadcast '{broadcast.GetBroadcastIdHash().ToString(BytesEncoding.Base64)}' " +
                $"has mismatch signature."
            );
        }

        BroadcastCheckResult result = _overlay.PrivacyRules.CheckBroadcast(
            broadcast,
            _overlay.OverlayId
        );

        if (result == BroadcastCheckResult.Forbidden)
        {
            throw new BroadcastException(
                $"Broadcast '{broadcast.GetBroadcastIdHash().ToString(BytesEncoding.Base64)}' " +
                $"forbidden by overlay rules."
            );
        }

        return new BroadcastSimpleReceiver(broadcast, result, _loggerFactory);
    }
    public override DateTime GetExpirationTime(BroadcastSimpleReceiver receiver)
    {
        DateTime date1 = receiver.StartTime.AddSeconds(IOverlayBroadcast.AcceptWindow);
        DateTime date2 = DateTimeOffset.FromUnixTimeSeconds(
            receiver.Date + IOverlayBroadcast.AcceptWindow
        ).UtcDateTime;

        return date1 > date2 ? date1 : date2;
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