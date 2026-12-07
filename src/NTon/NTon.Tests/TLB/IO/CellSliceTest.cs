using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;
using Xunit.Sdk;

namespace NTon.Tests.CellsTest.IO;

public class CellSliceTest
{
    private static readonly byte[] Data = [0b10100101, 0b01001011, 0b11101001, 0b01101110];
    private static readonly Cell[] Refs = [
        new(new byte[] { 0x01 }),
        new(new byte[] { 0x02 }),
        new(new byte[] { 0x03 }),
        new(new byte[] { 0x04 })
    ];

    [Fact]
    public void Clone()
    {
        CellSlice slice = Cell.BeginParse(Data, Refs);
        CellSlice clonedSlice = slice.Clone();

        AssertClone(ref slice, ref clonedSlice);

        slice.SkipBits(3);
        clonedSlice = slice.Clone();
        AssertClone(ref slice, ref clonedSlice);

        slice.SkipBits(5);
        slice.SkipRefs();
        clonedSlice = slice.Clone();
        AssertClone(ref slice, ref clonedSlice);

        slice.SkipRefs();
        clonedSlice = slice.Clone();
        AssertClone(ref slice, ref clonedSlice);

        Assert.Equal(Data.AsSpan(1), slice.Clone().LoadBitsAsBytes().AsSpan());
    }

    [Fact]
    public void SliceBytesOverflow()
    {
        CellSlice slice = Cell.BeginParse(Data, Refs);

        try
        {
            slice.Slice(Data.Length * BitsHelper.BitsInByte + 1, 1, true);
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException ex)
        {
            Assert.Equal("Not enough data. 32 bits are available from the 33 bits requested.", ex.Message);
        }

        Assert.Equal(0, slice.BitsUsed);
        Assert.Equal(0, slice.RefIndex);
    }

    [Fact]
    public void SliceRefsOverflow()
    {
        CellSlice slice = Cell.BeginParse(Data, Refs);

        try
        {
            slice.Slice(1, Refs.Length + 1, true);
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException ex)
        {
            Assert.Equal($"The maximum number ({Refs.Length}) of references has already been reached.", ex.Message);
        }

        Assert.Equal(0, slice.BitsUsed);
        Assert.Equal(0, slice.RefIndex);
    }

    [Fact]
    public void SlicePayload()
    {
        CellSlice originSlice = Cell.BeginParse(Data);
        int bitsAvailable = originSlice.BitsAvailable;
        int skipBits = 5;
        int sliceBits = BitsHelper.BitsInByte;

        CellSlice newSlice = originSlice.Slice(sliceBits);
        AssertPayloadSlice(ref newSlice, 0, sliceBits);
        Assert.Equal(bitsAvailable, originSlice.BitsAvailable);

        originSlice.SkipBits(skipBits);
        bitsAvailable -= skipBits;
        Assert.Equal(bitsAvailable, originSlice.BitsAvailable);

        newSlice = originSlice.Slice(sliceBits);
        AssertPayloadSlice(ref newSlice, skipBits, sliceBits);
        Assert.Equal(bitsAvailable, originSlice.BitsAvailable);

        newSlice = originSlice.Slice(sliceBits, load: true);
        bitsAvailable -= sliceBits;
        Assert.Equal(bitsAvailable, originSlice.BitsAvailable);

        AssertPayloadSlice(ref newSlice, skipBits, sliceBits);
        Assert.Equal(bitsAvailable, originSlice.BitsAvailable);
    }

    [Fact]
    public void SliceRefs()
    {
        CellSlice originSlice = Cell.BeginParse(Data, Refs);
        int refsAvailable = originSlice.RefsAvailable;
        int skipRefs = 2;
        int sliceRefs = 1;

        CellSlice newSlice = originSlice.Slice(0, sliceRefs);
        AssertRefsSlice(ref newSlice, 0, sliceRefs);
        Assert.Equal(refsAvailable, originSlice.RefsAvailable);

        originSlice.SkipRefs(skipRefs);
        refsAvailable -= skipRefs;
        Assert.Equal(refsAvailable, originSlice.RefsAvailable);

        newSlice = originSlice.Slice(0, sliceRefs);
        AssertRefsSlice(ref newSlice, skipRefs, sliceRefs);
        Assert.Equal(refsAvailable, originSlice.RefsAvailable);

        newSlice = originSlice.Slice(0, sliceRefs, load: true);
        refsAvailable -= sliceRefs;
        Assert.Equal(refsAvailable, originSlice.RefsAvailable);

        AssertRefsSlice(ref newSlice, skipRefs, sliceRefs);
        Assert.Equal(refsAvailable, originSlice.RefsAvailable);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(32, 2)]
    [InlineData(29, 1)]
    [InlineData(5, 2)]
    public void SkipAll(int bitsCount, int refsCount)
    {
        CellSlice slice = new(Data, new(Refs, 0, refsCount), bitsCount);
        CellSlice clonedSlice = slice.Clone();

        slice.SkipAll();
        clonedSlice.SkipBits(clonedSlice.BitsAvailable);
        clonedSlice.SkipRefs(clonedSlice.RefsAvailable);

        AssertClone(ref slice, ref clonedSlice);
    }

    [Fact]
    public void FromBuilder()
    {
        CellBuilder builder = Cell.BeginCell();
        int value = 1234567890;

        builder.StoreInt32(value);
        CellSlice slice = builder.ToSlice();

        AssertClone(ref slice, ref builder);
        Assert.Equal(value, slice.LoadInt32());

        try
        {
            builder.StoreInt32(value);
            ThrowsException.ForNoException(typeof(CellBuilderException));
        }
        catch (CellBuilderException ex)
        {
            Assert.Equal("The cell has already been built. Data storing is not possible.", ex.Message);
        }
    }

    [Fact]
    public void PreloadAsCell()
    {
        CellSlice originSlice = Cell.BeginParse(Data, Refs);

        Cell fullCell = originSlice.PreloadAsCell();
        Assert.Equal(Data.AsSpan(), fullCell.Payload.Span);
        Assert.Equal(Refs.AsSpan(), fullCell.Refs.Span);

        originSlice.SkipBits(10);
        originSlice.SkipRefs();
        Cell partialCell = originSlice.PreloadAsCell();
        Assert.Equal(new byte[] { 0b101111, 0b10100101, 0b10111010 }, partialCell.Payload.Span);
        Assert.Equal(Refs.AsSpan(1), partialCell.Refs.Span);

        originSlice.SkipBits(originSlice.BitsAvailable);
        originSlice.SkipRefs(originSlice.RefsAvailable);
        Assert.Equal(Cell.Empty, originSlice.PreloadAsCell());
    }

    [Fact]
    public void LoadAsCell()
    {
        CellSlice originSlice = Cell.BeginParse(Data, Refs);
        originSlice.SkipBits(10);
        originSlice.SkipRefs();

        Cell partialCell = originSlice.LoadAsCell();
        Assert.Equal(new byte[] { 0b101111, 0b10100101, 0b10111010 }, partialCell.Payload.Span);
        Assert.Equal(Refs.AsSpan(1), partialCell.Refs.Span);

        Assert.Equal(Cell.Empty, originSlice.PreloadAsCell());
    }
    private static void AssertClone(ref CellSlice slice, ref CellSlice cloneSlice)
    {
        Assert.Equal(slice.BytesLength, cloneSlice.BytesLength);
        Assert.Equal(slice.BitsLength, cloneSlice.BitsLength);
        Assert.Equal(slice.RefsCount, cloneSlice.RefsCount);
        Assert.Equal(slice.BitIndex, cloneSlice.BitIndex);
        Assert.Equal(slice.ByteIndex, cloneSlice.ByteIndex);
        Assert.Equal(slice.RefIndex, cloneSlice.RefIndex);
        Assert.Equal(slice.BytesAvailable, cloneSlice.BytesAvailable);
        Assert.Equal(slice.BitsUsed, cloneSlice.BitsUsed);
        Assert.Equal(slice.BitsAvailable, cloneSlice.BitsAvailable);
        Assert.Equal(slice.RefsAvailable, cloneSlice.RefsAvailable);
        Assert.Equal(slice.BitsAreShifted, cloneSlice.BitsAreShifted);
    }
    private static void AssertClone(ref CellSlice slice, ref CellBuilder cellBuilder)
    {
        Assert.Equal(cellBuilder.ByteIndex, slice.BytesLength);
        Assert.Equal(cellBuilder.BitsUsed, slice.BitsLength);
        Assert.Equal(cellBuilder.RefIndex, slice.RefsCount);
        Assert.Equal(cellBuilder.BitIndex, slice.BitIndex);
        Assert.Equal(0, slice.ByteIndex);
        Assert.Equal(cellBuilder.RefIndex, slice.RefIndex);
        Assert.Equal(cellBuilder.ByteIndex, slice.BytesAvailable);
        Assert.Equal(0, slice.BitsUsed);
        Assert.Equal(cellBuilder.BitsUsed, slice.BitsAvailable);
        Assert.Equal(cellBuilder.RefIndex, slice.RefsAvailable);
        Assert.Equal(cellBuilder.BitsAreShifted, slice.BitsAreShifted);
    }
    private static void AssertPayloadSlice(ref CellSlice slice, int bitsUsed, int bitsAvailable)
    {
        Assert.Equal(bitsUsed + bitsAvailable, slice.BitsLength);
        Assert.Equal(bitsUsed % BitsHelper.BitsInByte, slice.BitIndex);
        Assert.Equal(bitsUsed / BitsHelper.BitsInByte, slice.ByteIndex);
        Assert.Equal(bitsUsed, slice.BitsUsed);
        Assert.Equal(bitsAvailable, slice.BitsAvailable);
        Assert.Equal(Data.AsSpan(), slice.Payload);
        Assert.Equal(0, slice.RefsCount);
        Assert.Equal(0, slice.RefIndex);
        Assert.Equal(0, slice.RefsAvailable);
    }
    private static void AssertRefsSlice(ref CellSlice slice, int refsUsed, int refsAvailable)
    {
        Assert.Equal(refsUsed, slice.RefIndex);
        Assert.Equal(refsAvailable, slice.RefsAvailable);
        Assert.Equal(refsUsed + refsAvailable, slice.RefsCount);
        Assert.Equal(Refs.AsSpan(), slice.Refs);
        Assert.Equal(slice.BitsLength, slice.BitsAvailable);
        Assert.Equal(0, slice.BitIndex);
        Assert.Equal(0, slice.BitsUsed);
    }
}