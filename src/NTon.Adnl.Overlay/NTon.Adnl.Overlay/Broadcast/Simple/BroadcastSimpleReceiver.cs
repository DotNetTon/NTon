using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.TL;
using NTon.Utils;

namespace NTon.Adnl.Overlay;

public class BroadcastSimpleReceiver : IBroadcastReceiver
{
    public Hash BroadcastId { get; }
    public IPublicKey Source { get; }
    public IOverlayCertificate Certificate { get; }
    public DateTime StartTime { get; } = DateTime.UtcNow;
    public Hash DataHash { get; }
    public int Date { get; }
    public bool IsCompleted => true;
    public BroadcastCheckResult CheckResult { get; }

#if DEBUG
    private readonly ILogger? _logger;
#endif

    private readonly BroadcastSimple _broadcast;
    private bool _isDisposed;
    public BroadcastSimpleReceiver(
        BroadcastSimple broadcast,
        BroadcastCheckResult checkResult,
        ILoggerFactory? loggerFactory = null
    )
    {
        BroadcastId = broadcast.GetBroadcastIdHash();
        Source = broadcast.Source;
        Certificate = broadcast.Certificate;
        DataHash = broadcast.GetDataHash();
        Date = broadcast.Date;
        CheckResult = checkResult;
        _broadcast = broadcast;

#if DEBUG
        _logger = loggerFactory?.CreateLogger($"{GetType().Name}|{BroadcastId.ToString(BytesEncoding.Base64)}");
        _logger?.Trace("Received.");
#endif
    }
    public T GetData<T>()
        where T : IDeserializableTLSchema
        => TLSchemaMap.DeserializeSchema<T>(_broadcast.Data.Span);
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

#if DEBUG
            _logger?.Trace("Disposed.");
#endif
        }

        GC.SuppressFinalize(this);
    }
}