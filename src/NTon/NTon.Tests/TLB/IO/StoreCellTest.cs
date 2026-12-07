using System.Security.Cryptography;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;
using Xunit.Sdk;

namespace NTon.Tests.CellsTest.IO;

public class StoreCellTest
{
    private static readonly byte[] Bytes = RandomNumberGenerator.GetBytes(Cell.PayloadSizeNeeded - 2);

    [Fact]
    public void Empty()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreSlice(Cell.Empty);

        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(builder.BytesLength, builder.BytesAvailable);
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
        builder.StoreSlice(innerCell);

        Assert.Equal(BitsHelper.BytesInInt, builder.ByteIndex);
        Assert.Equal(builder.BytesLength - builder.ByteIndex, builder.BytesAvailable);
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
        builder.StoreSlice(innerCell);

        Assert.Equal(0, builder.ByteIndex);
        Assert.Equal(builder.BytesLength - builder.ByteIndex, builder.BytesAvailable);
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
        builder.StoreSlice(innerCell);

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
        builder.StoreSlice(innerCell);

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

        try
        {
            builder.StoreSlice(innerBuilder.EndCell());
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

        try
        {
            builder.StoreSlice(innerBuilder.EndCell());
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
}