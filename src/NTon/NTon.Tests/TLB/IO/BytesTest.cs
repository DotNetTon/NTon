using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Tests.CellsTest.IO;

public class BytesTest
{
    [Fact]
    public void ConstraintsWrite()
    {
        byte[] data = new byte[1];

        var ex1 = Assert.Throws<ArgumentOutOfRangeException>(() => Cell.BeginCell().StoreBytes(data, -1));
        Assert.Equal(
            $"bitsCount ('-1') must be greater than or equal to '1'. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was -1.",
            ex1.Message
        );

        ex1 = Assert.Throws<ArgumentOutOfRangeException>(() => Cell.BeginCell().StoreBytes(data, 0));
        Assert.Equal(
            $"bitsCount ('0') must be greater than or equal to '1'. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was 0.",
            ex1.Message
        );

        var ex2 = Assert.Throws<ArgumentException>(() => Cell.BeginCell().StoreBytes([], 1));
        Assert.Equal("The buffer is too small. The size must be at least 1 byte. (Parameter 'source')", ex2.Message);

        ex2 = Assert.Throws<ArgumentException>(() => Cell.BeginCell().StoreBytes(data, 9));
        Assert.Equal("The buffer is too small. The size must be at least 2 bytes. (Parameter 'source')", ex2.Message);

        var ex3 = Assert.Throws<CellBuilderException>(() => Cell.BeginCell([]).StoreBytes(data, 1));
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex3.Message);
    }

    [Fact]
    public void ConstraintsRead()
    {
        byte[] data = new byte[2];

        var ex1 = Assert.Throws<ArgumentOutOfRangeException>(
            () => Cell.BeginParse(data).LoadBitsAsBytesTo([], -1)
        );
        Assert.Equal(
            $"bitsCount ('-1') must be a non-negative and non-zero value. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was -1.",
            ex1.Message
        );

        ex1 = Assert.Throws<ArgumentOutOfRangeException>(
            () => Cell.BeginParse(data).LoadBitsAsBytesTo([], 0)
        );
        Assert.Equal(
            $"bitsCount ('0') must be a non-negative and non-zero value. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was 0.",
            ex1.Message
        );

        var ex2 = Assert.Throws<ArgumentException>(
            () => Cell.BeginParse(data).LoadBitsAsBytesTo([], 1)
        );
        Assert.Equal("The buffer is too small. The size must be at least 1 byte. (Parameter 'destination')", ex2.Message);

        ex2 = Assert.Throws<ArgumentException>(
            () => Cell.BeginParse(data).LoadBitsAsBytesTo(new byte[1], 9)
        );
        Assert.Equal("The buffer is too small. The size must be at least 2 bytes. (Parameter 'destination')", ex2.Message);

        var ex3 = Assert.Throws<CellSliceException>(
            () => Cell.BeginParse([]).LoadBitsAsBytesTo(new byte[1], 1)
        );
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex3.Message);
    }

    [Fact]
    public void Full()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0xFE, 0xC0];

        // write
        builder.StoreBytes(data);

        Assert.Equal(data.Length, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength - data.Length * BitsHelper.BitsInByte, builder.BitsAvailable);
        Assert.False(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(data, cell.Payload);

        // read
        AssertRead(cell, data, 0, data.Length * BitsHelper.BitsInByte);
    }

    [Fact]
    public void ShiftedFull()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0x7D, 0xC1];
        byte[] result = [0xEF, 0xB8, 0x30];
        int skipBits = 3;
        int bitsCount = data.Length * BitsHelper.BitsInByte;

        // write
        builder.StoreBits(true, skipBits);
        builder.StoreBytes(data);

        Assert.Equal(data.Length, builder.ByteIndex);
        Assert.Equal(3, builder.BitIndex);
        Assert.Equal(builder.BitsLength - bitsCount - skipBits, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(result, cell.Payload);

        // read
        AssertRead(cell, data, skipBits, bitsCount);
    }

    [Fact]
    public void FullOneByte()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0x7D];

        // write
        builder.StoreBytes(data);

        Assert.Equal(1, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength - BitsHelper.BitsInByte, builder.BitsAvailable);
        Assert.False(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(data, cell.Payload);

        // read
        AssertRead(cell, data, 0, data.Length * BitsHelper.BitsInByte);
    }

    [Fact]
    public void ShiftedFullOneByte()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0x7D];
        int skipBits = 3;

        // write
        builder.StoreBits(true, skipBits);
        builder.StoreBytes(data);

        Assert.Equal(1, builder.ByteIndex);
        Assert.Equal(3, builder.BitIndex);
        Assert.Equal(builder.BitsLength - BitsHelper.BitsInByte - skipBits, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(new byte[] { 0xEF, 0xB0 }, cell.Payload);

        // read
        AssertRead(cell, data, skipBits, data.Length * BitsHelper.BitsInByte);
    }

    [Fact]
    public void PartialOneByte()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0x7D];
        int bitsCount = 3;

        // write
        builder.StoreBytes(data, bitsCount);

        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(3, builder.BitIndex);
        Assert.Equal(builder.BitsLength - bitsCount, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(new byte[] { 0x70 }, cell.Payload);

        // read
        AssertRead(cell, [0b01100000], 0, bitsCount);
    }

    [Fact]
    public void ShiftedPartialOneByte()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0x7D];
        int bitsCount = 3;
        int skipCount = 3;

        // write
        builder.StoreBits(true, skipCount);
        builder.StoreBytes(data, bitsCount);

        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(6, builder.BitIndex);
        Assert.Equal(builder.BitsLength - bitsCount - skipCount, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(new byte[] { 0xEE }, cell.Payload);

        // read
        AssertRead(cell, [0b01100000], skipCount, bitsCount);
    }

    [Fact]
    public void PartialFewBytes()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0x7D, 0xCF, 0xFF];
        byte[] result = [0b01111101, 0b11001110];
        int bitsCount = 14;

        // write
        builder.StoreBytes(data, bitsCount);

        Assert.Equal(1, builder.ByteIndex);
        Assert.Equal(6, builder.BitIndex);
        Assert.Equal(builder.BitsLength - bitsCount, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(result, cell.Payload);

        // read
        AssertRead(cell, [0b01111101, 0b11001100], 0, bitsCount);
    }

    [Fact]
    public void ShiftedPartialFewBytes()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] data = [0x7D, 0xCF, 0xFF];
        int skipBits = 3;
        int bitsCount = 14;

        builder.StoreBits(true, 3);
        builder.StoreBytes(data, bitsCount);

        Assert.Equal(2, builder.ByteIndex);
        Assert.Equal(1, builder.BitIndex);
        Assert.Equal(builder.BitsLength - bitsCount - skipBits, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);

        Cell cell = builder.EndCell();
        Assert.Equal(new byte[] { 0xEF, 0xB9, 0xC0 }, cell.Payload);

        // read
        AssertRead(cell, [0b01111101, 0b11001100], skipBits, bitsCount);
    }

    [Fact]
    public void StoreBytesForEveryOffsetAndLength()
    {
        byte[] data = [
            0xA5, 0x4B, 0xE9, 0x6E, 0x31, 0xC7, 0x92, 0x5D,
            0x18, 0xD3, 0x76, 0xA9, 0x42, 0xEF, 0x05, 0xB8
        ];

        for (int bitOffset = 0; bitOffset < BitsHelper.BitsInByte; bitOffset++)
        {
            for (int bitsCount = 1; bitsCount <= data.Length * BitsHelper.BitsInByte; bitsCount++)
            {
                CellBuilder builder = Cell.BeginCell();
                builder.StoreBits(false, bitOffset);
                builder.StoreBytes(data, bitsCount);

                CellSlice slice = builder.EndCell().BeginParse();
                slice.SkipBits(bitOffset);

                int bytesCount = (bitsCount + BitsHelper.BitsInByte - 1) / BitsHelper.BitsInByte;
                byte[] expected = new byte[bytesCount];
                for (int i = 0; i < bitsCount; i++)
                {
                    if ((data[i / BitsHelper.BitsInByte] &
                         (1 << (BitsHelper.BitsInByte - 1 - i % BitsHelper.BitsInByte))) != 0)
                    {
                        expected[i / BitsHelper.BitsInByte] |=
                            (byte)(1 << (BitsHelper.BitsInByte - 1 - i % BitsHelper.BitsInByte));
                    }
                }

                Assert.Equal(expected, slice.LoadBitsAsBytes(bitsCount));
            }
        }
    }

    [Fact]
    public void ReadBitsAsBytesToForEveryOffsetAndLength()
    {
        byte[] data = [0xA5, 0x4B, 0xE9, 0x6E, 0x31, 0xC7, 0x92, 0x5D];

        for (int bitOffset = 0; bitOffset < BitsHelper.BitsInByte; bitOffset++)
        {
            for (int bitsCount = 1; bitsCount <= data.Length * BitsHelper.BitsInByte - bitOffset; bitsCount++)
            {
                CellSlice slice = Cell.BeginParse(data);
                slice.SkipBits(bitOffset);

                int bytesCount = (bitsCount + BitsHelper.BitsInByte - 1) / BitsHelper.BitsInByte;
                byte[] actual = new byte[bytesCount + 1];
                Array.Fill(actual, (byte)0xCC);

                slice.LoadBitsAsBytesTo(actual, bitsCount);

                byte[] expected = new byte[bytesCount];
                for (int i = 0; i < bitsCount; i++)
                {
                    int sourceBitIndex = bitOffset + i;
                    if ((data[sourceBitIndex / BitsHelper.BitsInByte] &
                         (1 << (BitsHelper.BitsInByte - 1 - sourceBitIndex % BitsHelper.BitsInByte))) != 0)
                    {
                        expected[i / BitsHelper.BitsInByte] |=
                            (byte)(1 << (BitsHelper.BitsInByte - 1 - i % BitsHelper.BitsInByte));
                    }
                }

                Assert.Equal(expected, actual.AsSpan(0, bytesCount).ToArray());
                Assert.Equal((byte)0xCC, actual[^1]);
            }
        }
    }

    private static void AssertRead(Cell cell, byte[] data, int skipBits, int bitsCount)
    {
        CellSlice slice = cell.BeginParse();
        slice.SkipBits(skipBits);

        int bitIndex = (skipBits + bitsCount) % BitsHelper.BitsInByte;
        Span<byte> buffer;

        if (bitIndex == 0)
        {
            // read
            Assert.Equal(data, slice.LoadBytes(data.Length));
            Assert.Equal(data.Length, slice.ByteIndex);
            Assert.Equal(0, slice.BytesAvailable);
            Assert.Equal(bitIndex, slice.BitIndex);
            Assert.Equal(0, slice.BitsAvailable);
            Assert.False(slice.BitsAreShifted);

            // read
            slice = cell.BeginParse();
            slice.SkipBits(skipBits);

            buffer = new byte[data.Length];
            slice.LoadBytesTo(buffer);

            Assert.Equal(data, buffer);
            Assert.Equal(data.Length, slice.ByteIndex);
            Assert.Equal(0, slice.BytesAvailable);
            Assert.Equal(bitIndex, slice.BitIndex);
            Assert.Equal(0, slice.BitsAvailable);
            Assert.False(slice.BitsAreShifted);
        }

        // read
        slice = cell.BeginParse();
        slice.SkipBits(skipBits);

        Assert.Equal(data, slice.LoadBitsAsBytes(bitsCount));
        Assert.Equal(slice.BitsUsed / BitsHelper.BitsInByte, slice.ByteIndex);
        Assert.Equal(0, slice.BytesAvailable);
        Assert.Equal(bitIndex, slice.BitIndex);
        Assert.Equal(0, slice.BitsAvailable);
        Assert.Equal(bitIndex != 0, slice.BitsAreShifted);

        // read
        slice = cell.BeginParse();
        slice.SkipBits(skipBits);

        buffer = new byte[data.Length];
        slice.LoadBitsAsBytesTo(buffer, bitsCount);

        Assert.Equal(data, buffer);
        Assert.Equal(slice.BitsUsed / BitsHelper.BitsInByte, slice.ByteIndex);
        Assert.Equal(0, slice.BytesAvailable);
        Assert.Equal(bitIndex, slice.BitIndex);
        Assert.Equal(0, slice.BitsAvailable);
        Assert.Equal(bitIndex != 0, slice.BitsAreShifted);

        slice.EndParse();
    }
}