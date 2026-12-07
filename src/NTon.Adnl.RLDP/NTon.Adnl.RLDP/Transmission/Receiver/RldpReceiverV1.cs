using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Represents a RLDP receiver provider version 1.
/// </summary>
public class RldpReceiverV1 : RldpReceiver
{
    public override RldpVersion RldpVersion => RldpVersion.V1;

    /// <inheritdoc/>
    public RldpReceiverV1(
        Hash transferId,
        IFecProtocol fecProtocol,
        int dataSize,
        ILoggerFactory? loggerFactory = null
    ) : base(transferId, fecProtocol, dataSize, loggerFactory) { }

    /// <inheritdoc cref="RldpReceiver(IRldpMessagePart, ILoggerFactory?)"/>
    public RldpReceiverV1(IRldpMessagePart part, ILoggerFactory? loggerFactory = null)
        : base(part, loggerFactory) { }
    protected override ITLSchema GetResponse(IRldpMessagePart part)
    {
        if (IsCompleted)
        {
            return new RldpCompleteV1
            {
                TransferId = part.TransferId,
                Part = part.Part
            };
        }

        return new RldpConfirmV1
        {
            TransferId = part.TransferId,
            Part = part.Part,
            SeqNo = part.SeqNo
        };
    }
}