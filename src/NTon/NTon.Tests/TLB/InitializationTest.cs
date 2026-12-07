using System.Security.Cryptography;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Tests.CellsTest;

public class InitializationTest
{
    private byte[] _data = [];
    private int _bitsCount;
    private Cell[] _refs = [];

    [Theory]
    [InlineData(4)]
    [InlineData(0)]
    [InlineData(1)]
    public void Refs(int refsCount)
    {
        _refs = new Cell[refsCount];

        Cell cell = new(_data, _refs);
        AssertCell(cell);

        CellSlice slice = Cell.BeginParse(_data, _refs);
        AssertSlice(ref slice);

        CellBuilder builder = Cell.BeginCell(_data, _refs);
        AssertBuilder(ref builder);
    }

    [Fact]
    public void RefsOutOfRange()
    {
        Action[] actions =
        [
            () => _ = new Cell(ReadOnlyMemory<byte>.Empty, new Cell[Cell.MaxRefs + 1]),
            () => _ = Cell.BeginParse(ReadOnlySpan<byte>.Empty, new Cell[Cell.MaxRefs + 1]),
            () => _ = Cell.BeginCell(Span<byte>.Empty, new Cell[Cell.MaxRefs + 1])
        ];

        foreach (Action action in actions)
        {
            ArgumentException ex = Assert.Throws<ArgumentException>(action);
            Assert.Equal(
                $"The number of references is greater than {Cell.MaxRefs}. (Parameter 'refs')",
                ex.Message
            );
        }
    }

    [Fact]
    public void PayloadOutOfRange()
    {
        Action[] actions =
        [
            () => _ = new Cell(new byte[Cell.PayloadSizeNeeded + 1], _refs, _bitsCount),
            () => _ = Cell.BeginParse(new byte[Cell.PayloadSizeNeeded + 1], _refs, _bitsCount),
            () => _ = Cell.BeginCell(new byte[Cell.PayloadSizeNeeded + 1], _refs, _bitsCount)
        ];

        foreach (Action action in actions)
        {
            ArgumentException ex = Assert.Throws<ArgumentException>(action);
            Assert.Equal(
                $"The number of bytes is greater than {Cell.PayloadSizeNeeded}. (Parameter 'payload')",
                ex.Message
            );
        }
    }

    [Fact]
    public void PayloadMissingMarkerBit()
    {
        _data = [0b0000_0000];
        _bitsCount = 5;

        ArgumentException ex = Assert.Throws<ArgumentException>(
            () => new Cell(_data, _refs, _bitsCount)
        );
        Assert.Equal(
            "Augmented cell marker bit is missing. Last byte is 0x00 (0), expected 0x04 (4). " +
            "(Parameter 'payload')",
            ex.Message
        );
    }

    [Fact]
    public void PayloadNonZeroTailBits()
    {
        _data = [0b0000_0111];
        _bitsCount = 5;

        ArgumentException ex = Assert.Throws<ArgumentException>(
            () => new Cell(_data, _refs, _bitsCount)
        );
        Assert.Equal(
            "The payload contains non-zero bits beyond the specified bits count. " +
            "Last byte is 0x07 (7), expected 0x04 (4). (Parameter 'payload')",
            ex.Message
        );
    }

    [Theory]
    [InlineData(Cell.MaxBitsCount)]
    [InlineData(0)]
    public void BitsCount(int bitsCount)
    {
        _data = CreateRandomPayload(bitsCount);
        _bitsCount = bitsCount;

        Cell cell = new(_data, _refs, _bitsCount);
        AssertCell(cell);

        CellSlice slice = Cell.BeginParse(_data, _refs, _bitsCount);
        AssertSlice(ref slice);

        CellBuilder builder = Cell.BeginCell(_data, _refs);
        AssertBuilder(ref builder);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(Cell.MaxBitsCount + 1)]
    public void BitsCountOutOfRange(int bitsCount)
    {
        Action[] actions =
        [
            () => _ = new Cell(_data, _refs, bitsCount),
            () => _ = Cell.BeginParse(_data, _refs, bitsCount),
            () => _ = Cell.BeginCell(_data, _refs, bitsCount)
        ];

        foreach (Action action in actions)
        {
            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(action);
            Assert.Equal(
                $"The number of bits must be between 0 and {Cell.MaxBitsCount}. (Parameter 'bitsCount')" +
                Environment.NewLine +
                $"Actual value was {bitsCount}.",
                ex.Message
            );
        }
    }

    [Fact]
    public void BuildCell()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreBits(true, 4);

        Assert.Equal(0b11111000, builder.EndCell().Payload.Span[0]);
        Assert.Equal(ReadOnlySpan<Cell>.Empty, builder.EndCell().Refs.Span);
    }

    [Fact]
    public void BuildCellWithBuffer()
    {
        CellBuilder builder = Cell.BeginCell([0xFF], [Cell.Empty]);
        builder.StoreBits(true, 4);

        Assert.Equal(0b11111000, builder.EndCell().Payload.Span[0]);
        Assert.Equal(ReadOnlySpan<Cell>.Empty, builder.EndCell().Refs.Span);
    }
    private void AssertCell(Cell cell)
    {
        Assert.Equal(_data.Length, cell.Payload.Length);
        Assert.Equal(_bitsCount, cell.BitsCount);
        Assert.Equal(_refs.Length, cell.Refs.Count);
    }
    private void AssertBuilder(ref CellBuilder builder)
    {
        Assert.Equal(_bitsCount / BitsHelper.BitsInByte, builder.BytesLength);
        Assert.Equal(_bitsCount / BitsHelper.BitsInByte, builder.BytesAvailable);
        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(_bitsCount, builder.BitsLength);
        Assert.Equal(_bitsCount, builder.BitsAvailable);
        Assert.Equal(0, builder.BitsUsed);
        Assert.False(builder.BitsAreShifted);
        Assert.Equal(_refs.Length, builder.RefsCount);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(_refs.Length, builder.RefsAvailable);
        Assert.True(builder.AreBitsAvailable(builder.BitsAvailable));
        Assert.True(builder.AreRefsAvailable(builder.RefsAvailable));
    }
    private void AssertSlice(ref CellSlice slice)
    {
        Assert.Equal(_bitsCount / BitsHelper.BitsInByte, slice.BytesLength);
        Assert.Equal(_bitsCount / BitsHelper.BitsInByte, slice.BytesAvailable);
        Assert.Equal(0, slice.ByteIndex);
        Assert.Equal(0, slice.BitIndex);
        Assert.Equal(_bitsCount, slice.BitsLength);
        Assert.Equal(_bitsCount, slice.BitsAvailable);
        Assert.Equal(0, slice.BitsUsed);
        Assert.False(slice.BitsAreShifted);
        Assert.Equal(_refs.Length, slice.RefsCount);
        Assert.Equal(0, slice.RefIndex);
        Assert.Equal(_refs.Length, slice.RefsAvailable);
        Assert.True(slice.AreBitsAvailable(slice.BitsAvailable));
        Assert.True(slice.AreRefsAvailable(slice.RefsAvailable));
    }
    private static byte[] CreateRandomPayload(int bitsCount)
    {
        int byteCount = (bitsCount + BitsHelper.BitsInByte - 1) / BitsHelper.BitsInByte;
        byte[] data = RandomNumberGenerator.GetBytes(byteCount);

        if (byteCount > 0)
        {
            int usedBitsInLastByte = bitsCount % BitsHelper.BitsInByte;

            if (usedBitsInLastByte != 0)
            {
                int unusedBits = BitsHelper.BitsInByte - usedBitsInLastByte;
                byte markerMask = (byte)(1 << (unusedBits - 1));
                byte tailMask = (byte)(markerMask - 1);

                data[^1] = (byte)((data[^1] & ~tailMask) | markerMask);
            }
        }

        return data;
    }
}