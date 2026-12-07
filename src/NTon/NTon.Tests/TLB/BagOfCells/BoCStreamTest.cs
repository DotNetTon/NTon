using NTon.TLB.Cells.Bag;

namespace NTon.Tests.CellsTest.BagOfCells;

public class BoCStreamTest
{
    [Fact]
    public void Byte()
    {
        byte[] data = [0x0A, 0x18, 0xF0, 0xE1];
        byte[] buffer = new byte[data.Length];
        BoCWriter writer = new(buffer);
        BoCReader reader = new(buffer);

        for (int i = 1; i <= data.Length; i++)
        {
            byte value = data[i - 1];

            writer.Write(value);
            Assert.Equal(i, writer.Position);
            Assert.Equal(data.AsSpan(0, i), buffer.AsSpan(0, i));
            Assert.Equal(value, reader.ReadByte());
            Assert.Equal(writer.Position, reader.Position);
        }

        Assert.Equal(data, buffer);
    }

    [Theory]
    [InlineData(10, new byte[] { 0x00, 0x0A })]
    [InlineData(2584, new byte[] { 0x0A, 0x18 })]
    public void Int16(short value, byte[] compareData)
    {
        byte[] buffer = new byte[2];
        BoCWriter writer = new(buffer);
        BoCReader reader = new(buffer);

        writer.Write(value);
        Assert.Equal(buffer.Length, writer.Position);
        Assert.Equal(compareData, buffer);
        Assert.Equal(value, reader.ReadInt16());
        Assert.Equal(writer.Position, reader.Position);
    }

    [Theory]
    [InlineData(10, 1, new byte[] { 0x0A })]
    [InlineData(2584, 2, new byte[] { 0x0A, 0x18 })]
    [InlineData(661744, 3, new byte[] { 0x0A, 0x18, 0xF0 })]
    [InlineData(169406689, 4, new byte[] { 0x0A, 0x18, 0xF0, 0xE1 })]
    public void Int32(int value, int bytesCount, byte[] compareData)
    {
        byte[] buffer = new byte[bytesCount];
        BoCWriter writer = new(buffer);
        BoCReader reader = new(buffer);

        writer.Write(value, bytesCount);
        Assert.Equal(bytesCount, writer.Position);
        Assert.Equal(compareData, buffer);
        Assert.Equal(value, reader.ReadInt32(bytesCount));
        Assert.Equal(writer.Position, reader.Position);
    }

    [Theory]
    [InlineData(10, new byte[] { 0x0A, 0x00, 0x00, 0x00 })]
    [InlineData(2584, new byte[] { 0x18, 0x0A, 0x00, 0x00 })]
    [InlineData(661744, new byte[] { 0xF0, 0x18, 0x0A, 0x00 })]
    [InlineData(169406689, new byte[] { 0xE1, 0xF0, 0x18, 0x0A })]
    public void UInt32(uint value, byte[] compareData)
    {
        byte[] buffer = new byte[4];
        BoCWriter writer = new(buffer);
        BoCReader reader = new(buffer);

        writer.Write(value);
        Assert.Equal(buffer.Length, writer.Position);
        Assert.Equal(compareData, buffer);
        Assert.Equal(value, reader.ReadOpCode());
        Assert.Equal(writer.Position, reader.Position);
    }

    [Fact]
    public void Bytes()
    {
        byte[] data = [0x0A, 0x18, 0xF0, 0xE1, 0xD1, 0xB4, 0x71, 0x3B];
        byte[] buffer = new byte[data.Length];
        BoCWriter writer = new(buffer);
        BoCReader reader = new(buffer);

        writer.Write(data.AsSpan(0, 4));
        Assert.Equal(4, writer.Position);
        Assert.Equal(data.AsSpan(0, 4), buffer.AsSpan(0, 4));
        Assert.Equal(data.AsSpan(0, 4), reader.ReadBytes(4).Span);
        Assert.Equal(writer.Position, reader.Position);

        writer.Write(data.AsSpan(4));
        Assert.Equal(data.Length, writer.Position);
        Assert.Equal(data, buffer);
        Assert.Equal(data.AsSpan(4, 4), reader.ReadBytes(4).Span);
        Assert.Equal(writer.Position, reader.Position);
    }
}