using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Represents a RLDP receiver provider.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="RldpReceiver"/> class.
/// </remarks>
/// <inheritdoc cref="FecReceiver(Hash, IFecProtocol, int, ILoggerFactory?)"/>
public abstract class RldpReceiver(
    Hash transferId,
    IFecProtocol fecProtocol,
    int dataSize,
    ILoggerFactory? loggerFactory = null
) : FecReceiver(transferId, fecProtocol, dataSize, loggerFactory), IRldpReceiver
{
    public abstract RldpVersion RldpVersion { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RldpReceiver"/> class.
    /// </summary>
    /// <param name="part">The RLDP message part.</param>
    /// <inheritdoc cref="FecReceiver(Hash, IFecProtocol, int, ILoggerFactory?)"/>
    public RldpReceiver(IRldpMessagePart part, ILoggerFactory? loggerFactory = null)
        : this(part.TransferId, part.FecType.FecProtocol, part.FecType.DataSize, loggerFactory) { }
    public virtual bool AddPart(IRldpMessagePart part, out ITLSchema response)
    {
        bool result = AddSymbol(part.SeqNo, part.Data, false);
        response = GetResponse(part);

        return result;
    }
    protected abstract ITLSchema GetResponse(IRldpMessagePart part);
}