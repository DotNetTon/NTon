using System.Security.Cryptography;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;
using Xunit.Sdk;

namespace NTon.Tests.CellsTest.IO;

public class StoreSliceTest
{
    private static readonly byte[] Bytes = RandomNumberGenerator.GetBytes(Cell.PayloadSizeNeeded - 2);

    [Fact]
    public void Empty()
    {
        CellBuilder builder = Cell.BeginCell();
        CellSlice slice = Cell.Empty.BeginParse();

        builder.StoreSlice(ref slice);

        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength, builder.BitsAvailable);
        Assert.False(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(Cell.Empty, builder.EndCell());
    }

    [Fact]
    public void WithoutRefs()
    {
        CellBuilder builder = Cell.BeginCell();
        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(123456789);

        Cell innerCell = innerBuilder.EndCell();
        CellSlice slice = innerCell.BeginParse();
        builder.StoreSlice(ref slice);

        Assert.Equal(BitsHelper.BytesInInt, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength - BitsHelper.BitsInInt, builder.BitsAvailable);
        Assert.False(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(innerCell, builder.EndCell());
    }

    [Fact]
    public void WithoutPayload()
    {
        CellBuilder builder = Cell.BeginCell();
        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreRef(Cell.Empty);

        Cell innerCell = innerBuilder.EndCell();
        CellSlice slice = innerCell.BeginParse();
        builder.StoreSlice(ref slice);

        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength, builder.BitsAvailable);
        Assert.False(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs - 1, builder.RefsAvailable);
        Assert.Equal(1, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(innerCell, builder.EndCell());
    }

    [Fact]
    public void WithPayloadAndRefs()
    {
        CellBuilder builder = Cell.BeginCell();
        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(123456789);
        innerBuilder.StoreRef(Cell.Empty);

        Cell innerCell = innerBuilder.EndCell();
        CellSlice slice = innerCell.BeginParse();
        builder.StoreSlice(ref slice);

        Assert.Equal(BitsHelper.BytesInInt, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength - BitsHelper.BitsInInt, builder.BitsAvailable);
        Assert.False(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs - 1, builder.RefsAvailable);
        Assert.Equal(1, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(innerCell, builder.EndCell());
    }

    [Fact]
    public void PartialPayload()
    {
        CellBuilder builder = Cell.BeginCell();
        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(123456789, 27);

        Cell innerCell = innerBuilder.EndCell();
        CellSlice slice = innerCell.BeginParse();
        builder.StoreSlice(ref slice);

        Assert.Equal(BitsHelper.BytesInInt - 1, builder.ByteIndex);
        Assert.Equal(3, builder.BitIndex);
        Assert.Equal(builder.BitsLength - BitsHelper.BitsInInt + 5, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(innerCell, builder.EndCell());
        Assert.Equal(
            Hash.FromHex("2671e87e77e80fcc2415dc574417158c07fbcafe42c8845e45629753a0893c72"),
            innerCell.GetHash()
        );
    }

    [Fact]
    public void OffsetPayload()
    {
        CellBuilder builder = Cell.BeginCell();
        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(123456789, 27);

        CellSlice slice = innerBuilder.EndCell().BeginParse();
        int skipBits = 16;

        slice.SkipBits(skipBits);
        builder.StoreSlice(ref slice);

        Assert.Equal(1, builder.ByteIndex);
        Assert.Equal(3, builder.BitIndex);
        Assert.Equal(builder.BitsLength - 11, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(
            Hash.FromHex("4095f4a4ea39b44ede508828dca88de128c2ad45c52ea6f2d4b6b2563f8e94ed"),
            builder.EndCell().GetHash()
        );
    }

    [Fact]
    public void ShiftedPayload()
    {
        CellBuilder builder = Cell.BeginCell();
        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(123456789, 27);

        CellSlice slice = innerBuilder.EndCell().BeginParse();
        int skipBits = 5;

        slice.SkipBits(skipBits);
        builder.StoreSlice(ref slice);

        Assert.Equal(2, builder.ByteIndex);
        Assert.Equal(6, builder.BitIndex);
        Assert.Equal(builder.BitsLength - 22, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(
            Hash.FromHex("c081887ddede0084bd4c14e77a716de40f245626d26540bd218fa721ee2041a0"),
            builder.EndCell().GetHash()
        );
    }

    [Fact]
    public void ShiftedOneBytePayload()
    {
        CellBuilder builder = Cell.BeginCell();
        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(123456789, 27);

        CellSlice slice = innerBuilder.EndCell().BeginParse();
        int skipBits = 25;

        slice.SkipBits(skipBits);
        builder.StoreSlice(ref slice);

        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(2, builder.BitIndex);
        Assert.Equal(builder.BitsLength - 2, builder.BitsAvailable);
        Assert.True(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(Hash.FromHex("099083b6a05f453c20851a61b264b6405e30d5c9830133849ed66de1893e4554"), builder.EndCell().GetHash());
    }

    [Fact]
    public void ShiftedOneBitPayload()
    {
        CellBuilder builder = Cell.BeginCell();
        CellSlice slice = Cell.BeginParse([0x58], bitsCount: 4);
        slice.SkipBits(3);

        builder.StoreBits(false, 5);
        builder.StoreBits(true, 2);
        builder.StoreSlice(ref slice);

        Assert.Equal(1, builder.ByteIndex);
        Assert.Equal(0, builder.BitIndex);
        Assert.Equal(builder.BitsLength - 8, builder.BitsAvailable);
        Assert.False(builder.BitsAreShifted);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);
        Assert.Equal(Hash.FromHex("E82EFC6669E40DEA4F74FA751236431A39D6C58B455A34B6D34988BA66AD257E"), builder.EndCell().GetHash());
    }

    [Fact]
    public void BytesOverflow()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreBytes(Bytes);

        for (int i = 1; i < Cell.MaxRefs; i++)
            builder.StoreRef(Cell.Empty);

        Assert.Equal(1, builder.BytesAvailable);
        Assert.Equal(15, builder.BitsAvailable);
        Assert.Equal(1, builder.RefsAvailable);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(12345678);
        innerBuilder.StoreRef(Cell.Empty);

        CellSlice slice = innerBuilder.EndCell().BeginParse();

        try
        {
            builder.StoreSlice(ref slice);
            ThrowsException.ForNoException(typeof(CellBuilderException));
        }
        catch (CellBuilderException ex)
        {
            Assert.Equal("Not enough data. 15 bits are available from the 32 bits requested.", ex.Message);
        }

        Assert.Equal(1, builder.BytesAvailable);
        Assert.Equal(15, builder.BitsAvailable);
        Assert.Equal(1, builder.RefsAvailable);
    }

    [Fact]
    public void RefsOverflow()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreBytes(Bytes);

        for (int i = 1; i < Cell.MaxRefs; i++)
            builder.StoreRef(Cell.Empty);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreUInt8(12);
        innerBuilder.StoreRef(Cell.Empty);
        innerBuilder.StoreRef(Cell.Empty);

        CellSlice slice = innerBuilder.EndCell().BeginParse();

        try
        {
            builder.StoreSlice(ref slice);
            ThrowsException.ForNoException(typeof(CellBuilderException));
        }
        catch (CellBuilderException ex)
        {
            Assert.Equal($"The maximum number ({Cell.MaxRefs}) of references has already been reached.", ex.Message);
        }

        Assert.Equal(1, builder.BytesAvailable);
        Assert.Equal(15, builder.BitsAvailable);
        Assert.Equal(1, builder.RefsAvailable);
    }

    [Fact]
    public void CannotStore()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreBytes(Bytes);

        for (int i = 1; i < Cell.MaxRefs; i++)
            builder.StoreRef(Cell.Empty);

        builder.EndCell();

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreInt32(12345678);
        innerBuilder.StoreRef(Cell.Empty);

        CellSlice slice = innerBuilder.EndCell().BeginParse();

        try
        {
            builder.StoreSlice(ref slice);
            ThrowsException.ForNoException(typeof(CellBuilderException));
        }
        catch (CellBuilderException ex)
        {
            Assert.Equal("The cell has already been built. Data storing is not possible.", ex.Message);
        }

        Assert.Equal(1, builder.BytesAvailable);
        Assert.Equal(15, builder.BitsAvailable);
        Assert.Equal(1, builder.RefsAvailable);
    }

    [Fact]
    public void SliceFromSlice()
    {
        CellBuilder builder = Cell.BeginCell();
        Cell[] refs =
        [
            new(new byte[] { 0x00 }),
            new(new byte[] { 0x01 }),
            new(new byte[] { 0x02 }),
            new(new byte[] { 0x03 }),
        ];
        int skipBits = 32;
        int sliceBits = 64;
        int skipBytes = skipBits / BitsHelper.BitsInByte;
        int sliceBytes = sliceBits / BitsHelper.BitsInByte;
        int skipRefs = 2;
        int sliceRefs = 1;

        CellSlice baseSlice = Cell.BeginParse(Bytes, refs);
        baseSlice.SkipBits(skipBits);
        baseSlice.SkipRefs(skipRefs);

        CellSlice slice = baseSlice.Slice(sliceBits, sliceRefs);

        builder.StoreSlice(ref slice);
        Cell cell = builder.EndCell();

        Assert.Equal(sliceBits, cell.BitsCount);
        Assert.Equal(sliceRefs, cell.Refs.Count);
        Assert.Equal(Bytes.AsSpan(skipBytes, sliceBytes), cell.Payload.Span);
        Assert.Equal(refs.AsSpan(skipRefs, sliceRefs), cell.Refs.Span);
    }
}