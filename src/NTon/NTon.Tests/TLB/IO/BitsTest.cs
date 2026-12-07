using System.Security.Cryptography;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Tests.CellsTest.IO;

public class BitsTest
{
    [Fact]
    public void ConstraintsWrite()
    {
        var ex1 = Assert.Throws<ArgumentOutOfRangeException>(() => Cell.BeginCell().StoreBits(false, -1));
        Assert.Equal(
            $"count ('-1') must be a non-negative value. (Parameter 'count'){Environment.NewLine}" +
            "Actual value was -1.",
            ex1.Message
        );

        var ex2 = Assert.Throws<CellBuilderException>(() => Cell.BeginCell([]).StoreBit(false));
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex2.Message);

        ex2 = Assert.Throws<CellBuilderException>(() => Cell.BeginCell([]).StoreBits(true, 1));
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex2.Message);

        ex2 = Assert.Throws<CellBuilderException>(() =>
        {
            CellBuilder builder = Cell.BeginCell([]);
            builder.EndCell();
            builder.StoreBits(true, 1);
        });
        Assert.Equal("The cell has already been built. Data storing is not possible.", ex2.Message);

        ex2 = Assert.Throws<CellBuilderException>(() =>
        {
            CellBuilder builder = Cell.BeginCell([]);
            builder.EndCell();
            builder.StoreBit(true);
        });
        Assert.Equal("The cell has already been built. Data storing is not possible.", ex2.Message);
    }

    [Fact]
    public void ConstraintsRead()
    {
        var ex1 = Assert.Throws<ArgumentOutOfRangeException>(() => Cell.BeginParse([]).SkipBits(-1));
        Assert.Equal(
            $"bitsCount ('-1') must be a non-negative value. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was -1.",
            ex1.Message
        );

        var ex2 = Assert.Throws<CellSliceException>(() => Cell.BeginParse([]).LoadBit());
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex2.Message);

        ex2 = Assert.Throws<CellSliceException>(() => Cell.BeginParse([]).SkipBit());
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex2.Message);

        ex2 = Assert.Throws<CellSliceException>(() => Cell.BeginParse([]).SkipBits(1));
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex2.Message);

        ex2 = Assert.Throws<CellSliceException>(() => Cell.BeginParse([]).SkipBits(10));
        Assert.Equal("Not enough data. 0 bits are available from the 10 bits requested.", ex2.Message);
    }

    [Fact]
    public void SkipBit()
    {
        byte[] data = [0xFF, 0xFF];
        CellSlice slice = Cell.BeginParse(data);
        int bitsCount = slice.BitsLength;

        for (int i = 0; i < BitsHelper.BitsInByte; i++)
        {
            Assert.Equal(0, slice.ByteIndex);
            Assert.Equal(i, slice.BitIndex);
            Assert.Equal(bitsCount--, slice.BitsAvailable);
            slice.SkipBit();
        }

        for (int i = 0; i < BitsHelper.BitsInByte; i++)
        {
            Assert.Equal(1, slice.ByteIndex);
            Assert.Equal(i, slice.BitIndex);
            Assert.Equal(bitsCount--, slice.BitsAvailable);
            slice.SkipBit();
        }

        slice.EndParse();
    }

    [Fact]
    public void SkipBits()
    {
        byte[] data = [0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF];
        CellSlice slice = Cell.BeginParse(data);
        int bitsCount = slice.BitsLength;

        slice.SkipBits(0);
        Assert.Equal(0, slice.ByteIndex);
        Assert.Equal(0, slice.BitIndex);
        Assert.Equal(bitsCount, slice.BitsAvailable);
        Assert.False(slice.BitsAreShifted);

        bitsCount -= 3;
        slice.SkipBits(3);
        Assert.Equal(0, slice.ByteIndex);
        Assert.Equal(3, slice.BitIndex);
        Assert.Equal(bitsCount, slice.BitsAvailable);
        Assert.True(slice.BitsAreShifted);

        bitsCount -= 6;
        slice.SkipBits(6);
        Assert.Equal(1, slice.ByteIndex);
        Assert.Equal(1, slice.BitIndex);
        Assert.Equal(bitsCount, slice.BitsAvailable);
        Assert.True(slice.BitsAreShifted);

        bitsCount -= 7;
        slice.SkipBits(7);
        Assert.Equal(2, slice.ByteIndex);
        Assert.Equal(0, slice.BitIndex);
        Assert.Equal(bitsCount, slice.BitsAvailable);
        Assert.False(slice.BitsAreShifted);

        bitsCount -= 18;
        slice.SkipBits(18);
        Assert.Equal(4, slice.ByteIndex);
        Assert.Equal(2, slice.BitIndex);
        Assert.Equal(bitsCount, slice.BitsAvailable);
        Assert.True(slice.BitsAreShifted);

        slice.SkipBits(bitsCount);
        slice.EndParse();
    }

    [Fact]
    public void StoreBit()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0b11111110, 0b01010000];
        int bitsCount = builder.BitsLength;
        bool[] firstByte = [true, true, true, true, true, true, true, false];
        bool[] secondByte = [false, true, false, true, false, false, false, false];

        // write
        for (int i = 0; i < firstByte.Length; i++)
        {
            Assert.Equal(0, builder.ByteIndex);
            Assert.Equal(i, builder.BitIndex);
            Assert.Equal(bitsCount--, builder.BitsAvailable);
            builder.StoreBit(firstByte[i]);
        }

        for (int i = 0; i < secondByte.Length; i++)
        {
            Assert.Equal(1, builder.ByteIndex);
            Assert.Equal(i, builder.BitIndex);
            Assert.Equal(bitsCount--, builder.BitsAvailable);
            builder.StoreBit(secondByte[i]);
        }

        Cell cell = builder.EndCell();
        Assert.Equal(data, cell.Payload);

        // read
        CellSlice slice = cell.BeginParse();
        bitsCount = slice.BitsLength;

        for (int i = 0; i < firstByte.Length; i++)
        {
            Assert.Equal(0, slice.ByteIndex);
            Assert.Equal(i, slice.BitIndex);
            Assert.Equal(bitsCount--, slice.BitsAvailable);
            Assert.Equal(firstByte[i], slice.LoadBit());
        }

        for (int i = 0; i < secondByte.Length; i++)
        {
            Assert.Equal(1, slice.ByteIndex);
            Assert.Equal(i, slice.BitIndex);
            Assert.Equal(bitsCount--, slice.BitsAvailable);
            Assert.Equal(secondByte[i], slice.LoadBit());
        }

        slice.EndParse();
    }

    [Fact]
    public void StoreBitAfterByte()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0xFF];
        int bitsCount = 7;

        // write
        builder.StoreUInt8(127, bitsCount);
        builder.StoreBit(true);

        Assert.Equal(1, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength - BitsHelper.BitsInByte, builder.BitsAvailable);

        Cell cell = builder.EndCell();
        Assert.Equal(data, cell.Payload);

        // read
        CellSlice slice = cell.BeginParse();
        slice.LoadUInt8(bitsCount);

        Assert.True(slice.LoadBit());
        Assert.Equal(1, slice.ByteIndex);
        Assert.Equal(0, slice.BitIndex);
        Assert.Equal(0, slice.BitsAvailable);
        Assert.Equal(0, slice.BytesAvailable);

        slice.EndParse();
    }

    [Theory]
    [InlineData(true, 5, false, 2, new byte[] { 0xF9 })]
    [InlineData(false, 5, true, 2, new byte[] { 0x7 })]
    public void StoreBits(bool value, int bitsCount, bool offsetValue, int bitsOffset, byte[] excepted)
    {
        CellBuilder builder = Cell.BeginCell(RandomNumberGenerator.GetBytes(8));
        builder.StoreBits(value, bitsCount);

        if (bitsOffset > 0)
            builder.StoreBits(offsetValue, bitsOffset);

        Cell cell = builder.EndCell();

        Assert.Equal(excepted, cell.Payload);
        Assert.Equal(bitsOffset + bitsCount, builder.BitsUsed);
    }

    [Theory]
    [InlineData(true, 8, 0xFF, 0, new byte[] { 0xFF, 0xAA })]
    [InlineData(false, 8, 0xFF, 0, new byte[] { 0x00, 0xAA })]
    [InlineData(true, 5, 0xFF, 0, new byte[] { 0xFD, 0x54 })]
    [InlineData(false, 5, 0xFF, 0, new byte[] { 0x05, 0x54 })]
    [InlineData(true, 10, 0xFF, 0, new byte[] { 0xFF, 0xEA, 0xA0 })]
    [InlineData(false, 10, 0xFF, 0, new byte[] { 0x00, 0x2A, 0xA0 })]
    [InlineData(true, 5, 0xFF, 2, new byte[] { 0xFF, 0x55 })]
    [InlineData(false, 5, 0xFF, 2, new byte[] { 0xC1, 0x55 })]
    [InlineData(true, 8, 0xFF, 2, new byte[] { 0xFF, 0xEA, 0xA0 })]
    [InlineData(false, 8, 0xFF, 2, new byte[] { 0xC0, 0x2A, 0xA0 })]
    [InlineData(true, 10, 0xFF, 2, new byte[] { 0xFF, 0xFA, 0xA8 })]
    [InlineData(false, 10, 0xFF, 2, new byte[] { 0xC0, 0x0A, 0xA8 })]
    [InlineData(true, 16, 0xFF, 2, new byte[] { 0xFF, 0xFF, 0xEA, 0xA0 })]
    [InlineData(false, 16, 0xFF, 2, new byte[] { 0xC0, 0x00, 0x2A, 0xA0 })]
    [InlineData(true, 2, 0x00, 29, new byte[] { 0x00, 0x00, 0x00, 0x07, 0x55 })]
    public void StoreBitsWithSuffix(bool value, int bitsCount, int offsetValue, int bitsOffset, byte[] excepted)
    {
        CellBuilder builder = Cell.BeginCell(RandomNumberGenerator.GetBytes(8));

        if (bitsOffset > 0)
        {
            builder.StoreInt32(offsetValue, bitsOffset);
            Assert.Equal(bitsOffset, builder.BitsUsed);
        }

        builder.StoreBits(value, bitsCount);
        builder.StoreUInt8(0xAA);

        Cell cell = builder.EndCell();

        Assert.Equal(excepted, cell.Payload);
        Assert.Equal(bitsOffset + bitsCount + 8, builder.BitsUsed);
    }
}