using System.Security.Cryptography;
using NTon.TL;

namespace NTon.Tests.TL;

public class TLArrayTest
{
    private const byte Value = 0x11;

    [Fact]
    public void Zero()
    {
        byte[] data = new byte[4];
        TLWriter writer = new(data);
        writer.AllocateTLArray(0);

        Assert.Equal(0, writer.AvailableLength);
        Assert.Equal([], new TLReader(data).ReadTLArray());
    }

    [Fact]
    public void Short()
    {
        int arraySizeLength = 1;
        int allocateLength = 3;
        byte[] bytes = new byte[allocateLength + arraySizeLength];
        byte[] compare = [(byte)allocateLength, Value, Value, Value];
        TLWriter writer = new(bytes);
        Span<byte> allocated = writer.AllocateTLArray(allocateLength);

        FillArray(allocated);
        writer.EndWrite();

        Assert.Equal(allocateLength, allocated.Length);
        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        ReadOnlySpan<byte> array = reader.ReadTLArray();
        reader.EndRead();

        Assert.Equal(allocateLength, array.Length);
        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(array, allocated);
    }

    [Fact]
    public void ShortMin()
    {
        int arraySizeLength = 1;
        int padding = 2;
        int allocateLength = 1;
        byte[] bytes = new byte[allocateLength + arraySizeLength + padding];
        byte[] compare = [(byte)allocateLength, Value, 0x00, 0x00];
        TLWriter writer = new(bytes);
        Span<byte> allocated = writer.AllocateTLArray(allocateLength);

        FillArray(allocated);
        writer.EndWrite();

        Assert.Equal(allocateLength, allocated.Length);
        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        ReadOnlySpan<byte> array = reader.ReadTLArray();
        reader.EndRead();

        Assert.Equal(allocateLength, array.Length);
        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(array, allocated);
    }

    [Fact]
    public void ShortMax()
    {
        int arraySizeLength = 1;
        int padding = 2;
        int allocateLength = 253;
        byte[] bytes = new byte[allocateLength + arraySizeLength + padding];
        byte[] compare = new byte[bytes.Length];
        TLWriter writer = new(bytes);
        Span<byte> allocated = writer.AllocateTLArray(allocateLength);

        FillArray(allocated);
        FillArray(compare, arraySizeLength, compare.Length - padding);
        writer.EndWrite();

        compare[0] = (byte)allocateLength;

        Assert.Equal(allocateLength, allocated.Length);
        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        ReadOnlySpan<byte> array = reader.ReadTLArray();
        reader.EndRead();

        Assert.Equal(allocateLength, array.Length);
        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(array, allocated);
    }

    [Fact]
    public void Long()
    {
        int arraySizeLength = 4;
        int allocateLength = 396;
        byte[] bytes = new byte[allocateLength + arraySizeLength];
        byte[] compare = new byte[bytes.Length];

        FillArray(compare);

        compare[0] = 0xFE;
        compare[1] = 0x8C;
        compare[2] = 0x01;
        compare[3] = 0x00;

        TLWriter writer = new(bytes);
        Span<byte> allocated = writer.AllocateTLArray(allocateLength);

        for (int i = 0; i < allocateLength; i++)
            allocated[i] = Value;

        writer.EndWrite();

        Assert.Equal(allocateLength, allocated.Length);
        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        ReadOnlySpan<byte> array = reader.ReadTLArray();
        reader.EndRead();

        Assert.Equal(allocateLength, array.Length);
        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(array, allocated);
    }

    [Fact]
    public void LongMin()
    {
        int arraySizeLength = 4;
        int padding = 2;
        int allocateLength = 254;
        byte[] bytes = new byte[allocateLength + arraySizeLength + padding];
        byte[] compare = new byte[bytes.Length];
        TLWriter writer = new(bytes);
        Span<byte> allocated = writer.AllocateTLArray(allocateLength);

        FillArray(allocated);
        FillArray(compare, arraySizeLength, compare.Length - padding);
        writer.EndWrite();

        compare[0] = 0xFE;
        compare[1] = (byte)allocateLength;

        Assert.Equal(allocateLength, allocated.Length);
        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        ReadOnlySpan<byte> array = reader.ReadTLArray();
        reader.EndRead();

        Assert.Equal(allocateLength, array.Length);
        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(array, allocated);
    }

    [Fact]
    public void LongMax()
    {
        int arraySizeLength = 4;
        int padding = 1;
        int allocateLength = 16777215;
        byte[] bytes = new byte[allocateLength + arraySizeLength + padding];
        byte[] compare = new byte[bytes.Length];
        TLWriter writer = new(bytes);
        Span<byte> allocated = writer.AllocateTLArray(allocateLength);

        FillArray(allocated);
        FillArray(compare, arraySizeLength, compare.Length - padding);
        writer.EndWrite();

        compare[0] = 0xFE;
        compare[1] = 0xFF;
        compare[2] = 0xFF;
        compare[3] = 0xFF;

        Assert.Equal(allocateLength, allocated.Length);
        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        ReadOnlySpan<byte> array = reader.ReadTLArray();
        reader.EndRead();

        Assert.Equal(allocateLength, array.Length);
        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(array, allocated);
    }

    [Fact]
    public void WritePadding()
    {
        int arraySizeLength = 1;
        int padding = 2;
        int allocateLength = 1;
        byte[] bytes = new byte[allocateLength + arraySizeLength + padding];

        RandomNumberGenerator.Fill(bytes);

        byte[] compare = [(byte)allocateLength, Value, 0x00, 0x00];
        TLWriter writer = new(bytes);
        Span<byte> allocated = writer.AllocateTLArray(allocateLength);

        FillArray(allocated);
        writer.EndWrite();

        Assert.True(bytes.SequenceEqual(compare));
    }
    private static void FillArray(Span<byte> array) => FillArray(array, 0, array.Length);
    private static void FillArray(Span<byte> span, int offset, int count)
    {
        for (int i = offset; i < count; i++)
            span[i] = Value;
    }
}