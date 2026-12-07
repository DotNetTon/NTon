using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Represents a RLDP sender provider.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="RldpSender"/> class.
/// </remarks>
/// <inheritdoc cref="FecSender(Hash, IFecProtocol, ReadOnlyMemory{byte}, ILoggerFactory?)"/>
public abstract class RldpSender(
    Hash transferId,
    IFecProtocol fecProtocol,
    ReadOnlyMemory<byte> data,
    ILoggerFactory? loggerFactory = null
) : FecSender(transferId, fecProtocol, data, loggerFactory), IRldpSender
{
    public abstract RldpVersion RldpVersion { get; }
    private int _seqNoCounter = -1;
    public virtual ITLSchema GetNextMessage()
    {
        int seqNo = Interlocked.Increment(ref _seqNoCounter);

        return GetPart(seqNo, GenerateSymbol(seqNo));
    }
    public virtual ITLSchema GetNextMessage(Memory<byte> dataBuffer)
    {
        int seqNo = Interlocked.Increment(ref _seqNoCounter);
        GenerateSymbol(seqNo, dataBuffer.Span);

        return GetPart(seqNo, dataBuffer);
    }
    protected abstract ITLSchema GetPart(int seqNo, ReadOnlyMemory<byte> data);
    public void OnConfirm(IRldpConfirm confirm) => OnConfirm(confirm.SeqNo);
    public void OnComplete(IRldpComplete complete) => Complete();
    public static RldpSender Create(
        RldpVersion version,
        Hash transferId,
        IFecProtocol fecProtocol,
        ReadOnlyMemory<byte> data,
        ILoggerFactory? loggerFactory = null
    )
    {
        return version switch
        {
            RldpVersion.V1 => new RldpSenderV1(transferId, fecProtocol, data, loggerFactory),
            RldpVersion.V2 => new RldpSenderV2(transferId, fecProtocol, data, loggerFactory),
            _ => throw new NotSupportedException($"RLDP version {version} not supported.")
        };
    }
}