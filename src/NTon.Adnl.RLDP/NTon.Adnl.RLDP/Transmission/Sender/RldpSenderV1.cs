using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Represents a RLDP sender provider version 1.
/// </summary>
/// <inheritdoc cref="RldpSender(Hash, IFecProtocol, ReadOnlyMemory{byte}, ILoggerFactory?)"/>
public class RldpSenderV1(
    Hash transferId,
    IFecProtocol fecProtocol,
    ReadOnlyMemory<byte> data,
    ILoggerFactory? loggerFactory = null
) : RldpSender(transferId, fecProtocol, data, loggerFactory)
{
    public override RldpVersion RldpVersion => RldpVersion.V1;
    protected override ITLSchema GetPart(int seqNo, ReadOnlyMemory<byte> data)
    {
        return new RldpMessagePartV1
        {
            TransferId = TransferId,
            FecType = FecType,
            SeqNo = seqNo,
            TotalSize = DataSize,
            Data = new(data)
        };
    }
}