using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.FEC.TL;
using NTon.Logging;

namespace NTon.Adnl.RLDP;

public class RldpReceiverCollection : TransfersCollection<IRldpReceiver, IRldpMessagePart>, IDisposable
{
    public TimeSpan TTL { get; }

    private readonly ILoggerFactory? _loggerFactory;
    private readonly System.Timers.Timer _cleanupTimer;
    private bool _isDisposed;
    public RldpReceiverCollection(TimeSpan ttl, ILoggerFactory? loggerFactory = null)
    {
        TTL = ttl;
        _loggerFactory = loggerFactory;
        _cleanupTimer = new(TimeSpan.FromSeconds(10));
        _cleanupTimer.Elapsed += (_, _) => RemoveExpired();
        _cleanupTimer.Start();
    }
    public override IRldpReceiver ValueFactory(IRldpMessagePart part)
    {
        IFecType fecType = part.FecType;

        if (fecType.SymbolSize != IFecType.DefaultSymbolSize)
        {
            throw new ArgumentException(
                $"The property '{nameof(IFecType.SymbolSize)}' is not equals to '{IFecType.DefaultSymbolSize}'.",
                nameof(part)
            );
        }

        return part switch
        {
            RldpMessagePartV1 => new RldpReceiverV1(part, _loggerFactory),
            RldpMessagePartV2 => new RldpReceiverV2(part, _loggerFactory),
            _ => throw new NotSupportedException(
                $"Receiver for message parts of type '{part.GetType().Name}' is not implemented."
            )
        };
    }
    public override DateTime GetExpirationTime(IRldpReceiver receiver) => receiver.StartTime.Add(TTL);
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