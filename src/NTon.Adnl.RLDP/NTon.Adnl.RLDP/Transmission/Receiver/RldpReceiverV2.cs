using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Represents a RLDP receiver provider version 2.
/// </summary>
public class RldpReceiverV2 : RldpReceiver
{
    public override RldpVersion RldpVersion => RldpVersion.V2;

    /// <inheritdoc/>
    public RldpReceiverV2(
        Hash transferId,
        IFecProtocol fecProtocol,
        int dataSize,
        ILoggerFactory? loggerFactory = null
    ) : base(transferId, fecProtocol, dataSize, loggerFactory) { }

    /// <inheritdoc cref="RldpReceiver(IRldpMessagePart, ILoggerFactory?)"/>
    public RldpReceiverV2(IRldpMessagePart part, ILoggerFactory? loggerFactory = null)
        : base(part, loggerFactory) { }
    protected override ITLSchema GetResponse(IRldpMessagePart part)
    {
        if (IsCompleted)
        {
            return new RldpCompleteV2
            {
                TransferId = part.TransferId,
                Part = part.Part
            };
        }

        return new RldpConfirmV2
        {
            TransferId = part.TransferId,
            Part = part.Part,
            SeqNo = part.SeqNo, // not implemented
            ReceivedCount = part.SeqNo, // not implemented
            ReceivedMask = part.SeqNo // not implemented
        };
    }
}