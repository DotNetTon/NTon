using System.Buffers.Binary;

namespace NTon.FEC.Tests.Mocks;

public abstract class FecEncoderMock : IFecEncoder
{
    public abstract int SymbolSize { get; }
    public ReadOnlyMemory<byte> GenerateSymbol(int seqNo)
    {
        byte[] data = new byte[SymbolSize];
        BinaryPrimitives.WriteInt32LittleEndian(data, seqNo);

        return data;
    }
    public void GenerateSymbol(int seqNo, Span<byte> destination)
    {
        Assert.Equal(SymbolSize, destination.Length);
        BinaryPrimitives.WriteInt32LittleEndian(destination, seqNo);
    }
}