using NTon.Logging;

namespace NTon.FEC;

/// <summary>
/// Represents a FEC receiver provider.
/// </summary>
/// <inheritdoc cref="FecTransmitter(Hash, IFecProtocol, int, ILoggerFactory?)"/>
public abstract class FecReceiver(
    Hash transferId,
    IFecProtocol fecProtocol,
    int dataSize,
    ILoggerFactory? loggerFactory = null
) : FecTransmitter(transferId, fecProtocol, dataSize, loggerFactory), IFecReceiver
{
    public int ReceivedCount { get; private set; }
    public int MaxSeqNo { get; private set; }
    public int OverloadCount { get; private set; }
    public int OverloadSeqNo { get; private set; }

    private readonly Lock _syncRoot = new();
    private readonly IFecDecoder _decoder = fecProtocol.GetDecoder(dataSize);
    public bool AddSymbol(int seqNo, ReadOnlyMemory<byte> data, bool copy = true)
    {
        lock (_syncRoot)
        {
            if (!IsCompleted)
            {
                ReceivedCount++;

                if (seqNo > MaxSeqNo)
                    MaxSeqNo = seqNo;

                if (!_decoder.AddSymbol(seqNo, data))
                    return false;

                Complete();

                return true;
            }

            OverloadCount++;

            if (seqNo > OverloadSeqNo)
                OverloadSeqNo = seqNo;

            return false;
        }
    }
    public byte[] Decode() => _decoder.Decode();
    public int Decode(Span<byte> destination) => _decoder.Decode(destination);
    public override string ToString() => _decoder.ToString() ?? string.Empty;
}