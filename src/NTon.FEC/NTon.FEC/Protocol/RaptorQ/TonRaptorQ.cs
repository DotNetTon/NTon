using System.Buffers;
using NTon.FEC.RaptorQ;
using NTon.FEC.TL;

namespace NTon.FEC;

public class TonRaptorQ : IFecProtocol
{
    public static TonRaptorQ Instance { get; } = new();
    public string Name => "RaptorQ";
    public int SymbolSize => IFecType.DefaultSymbolSize;

    private readonly RaptorQ.RaptorQ _raptorQ = new(IFecType.DefaultSymbolSize);
    private readonly ArrayPool<byte> _arrayPool = ArrayPool<byte>.Create(IFecType.DefaultSymbolSize, 100);
    public IFecDecoder GetDecoder(int dataSize)
        => new TonRaptorQDecoder(_raptorQ.GetParameters(dataSize));
    public IFecEncoder GetEncoder(ReadOnlyMemory<byte> data)
        => new TonRaptorQEncoder(_raptorQ.GetParameters(data.Length), data);
    public IFecType GetOti(int dataSize) => new FecRaptorQ(dataSize);
    public byte[] RentBuffer() => _arrayPool.Rent(SymbolSize);
    public void ReturnBuffer(byte[] buffer) => _arrayPool.Return(buffer, true);
    public class TonRaptorQDecoder(Parameters oti) : Decoder(oti), IFecDecoder
    {
        public override string ToString()
        {
            return
                $"NumberOfSymbols: {Parameters.NumberOfSymbols}, " +
                $"Source: {SourceSymbolsCount}, " +
                $"Repair: {RepairSymbolsCount}";
        }
    }
    public class TonRaptorQEncoder(Parameters oti, ReadOnlyMemory<byte> data)
        : Encoder(oti, data), IFecEncoder;
}