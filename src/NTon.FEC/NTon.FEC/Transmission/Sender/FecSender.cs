using NTon.FEC.TL;
using NTon.Logging;

namespace NTon.FEC;

/// <summary>
/// Represents a FEC sender provider.
/// </summary>
/// <param name="fecProtocol">The FEC protocol.</param>
/// <param name="data">The data to be transmitted.</param>
/// <inheritdoc cref="FecTransmitter(Hash, IFecProtocol, int, ILoggerFactory?)"/>
public abstract class FecSender(
    Hash transferId,
    IFecProtocol fecProtocol,
    ReadOnlyMemory<byte> data,
    ILoggerFactory? loggerFactory = null
) : FecTransmitter(transferId, fecProtocol, data.Length, loggerFactory), IFecSender
{
    public IFecType FecType { get; } = fecProtocol.GetOti(data.Length);
    public int MaxConfirmedSeqNo { get; private set; }

    private readonly IFecEncoder _encoder = fecProtocol.GetEncoder(data);
    public ReadOnlyMemory<byte> GenerateSymbol(int seqNo) => _encoder.GenerateSymbol(seqNo);
    public void GenerateSymbol(int seqNo, Span<byte> destination) => _encoder.GenerateSymbol(seqNo, destination);
    public void OnConfirm(int seqNo)
    {
        if (seqNo > MaxConfirmedSeqNo)
            MaxConfirmedSeqNo = seqNo;
    }
}