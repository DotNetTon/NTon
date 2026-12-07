using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;
using NTon.TLB.Cells.Exotic;
using NTon.Utils;

namespace NTon.Tests.CellsTest.BagOfCells;

public class BoCSerializeTest
{
    [Fact]
    public void CacheBitsWithoutIndex()
    {
        ArgumentException ex = Assert.Throws<ArgumentException>(
            () => Cell.Empty.ToBoC(new BoCParams { WithCache = true })
        );
        Assert.Equal("Flag can't be set without False flag. (Parameter 'HasCacheBits')", ex.Message);
    }

    [Fact]
    public void NumberOfRootCellsZero()
    {
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new BoC(Array.Empty<Cell>())
        );
        Assert.Equal(
            "NumberOfRootCells ('0') must be greater than or equal to '1'. (Parameter 'NumberOfRootCells')" +
            Environment.NewLine +
            "Actual value was 0.",
            ex.Message
        );
    }

    [Fact]
    public void DocTest()
    {
        Cell cell = new(new byte[] { 0xC0 }, new Cell[] {
            new(new byte[] { 0x0A, 0xAA, 0xAA }, []),
            new(new byte[] { 0xFF }, new Cell[] {
                new(new byte[] { 0x0A, 0xAA, 0xAA }, [])
            }, 7)
        }, 1);

        BoC boc = cell.ToBoC();

        Assert.False(boc.HasIndex);
        Assert.False(boc.HasCrc32C);
        Assert.False(boc.HasCacheBits);
        Assert.Equal(0, boc.Flags);
        Assert.Equal(1, boc.CellNumSizeBytes);
        Assert.Equal(1, boc.DataSizeBytes);
        Assert.Equal(1, boc.NumberOfRootCells);
        Assert.Equal(0, boc.Absent);
        Assert.Equal(3, boc.NumberOfCells);
        Assert.Equal(14, boc.DataLength);
        Assert.Single(boc.RootCells);
        Assert.Equal(
            "B5EE9C7201010301000E000201C002010101FF0200060AAAAA",
            boc.ToString(BytesEncoding.Hex)
        );
    }

    [Fact]
    public void WithCrc()
    {
        Cell cell = new(new byte[] { 0xC0 }, new Cell[] {
            new(new byte[] { 0x0A, 0xAA, 0xAA }, []),
            new(new byte[] { 0xFF }, new Cell[] {
                new(new byte[] { 0x0A, 0xAA, 0xAA }, [])
            }, 7)
        }, 1);

        BoC boc = cell.ToBoC(new BoCParams { WithCrc = true });

        Assert.False(boc.HasIndex);
        Assert.True(boc.HasCrc32C);
        Assert.False(boc.HasCacheBits);
        Assert.Equal(0, boc.Flags);
        Assert.Equal(1, boc.CellNumSizeBytes);
        Assert.Equal(1, boc.DataSizeBytes);
        Assert.Equal(1, boc.NumberOfRootCells);
        Assert.Equal(0, boc.Absent);
        Assert.Equal(3, boc.NumberOfCells);
        Assert.Equal(14, boc.DataLength);
        Assert.Single(boc.RootCells);
        Assert.Equal(
            "B5EE9C7241010301000E000201C002010101FF0200060AAAAA50D7F591",
            boc.ToString(BytesEncoding.Hex)
        );
    }

    [Fact]
    public void DeepRecursive()
    {
        Cell cell = new(new byte[] { 0xC0 }, new Cell[] {
            new(new byte[] { 0xFF }, new Cell[] {
                new(new byte[] { 0x0A, 0xAA, 0xAA }, new Cell[] {
                    new(new byte[] { 0x0A }, [])
                })
            }, 7)
        }, 1);

        BoC boc = cell.ToBoC();

        Assert.False(boc.HasIndex);
        Assert.False(boc.HasCrc32C);
        Assert.False(boc.HasCacheBits);
        Assert.Equal(0, boc.Flags);
        Assert.Equal(1, boc.CellNumSizeBytes);
        Assert.Equal(1, boc.DataSizeBytes);
        Assert.Equal(1, boc.NumberOfRootCells);
        Assert.Equal(0, boc.Absent);
        Assert.Equal(4, boc.NumberOfCells);
        Assert.Equal(17, boc.DataLength);
        Assert.Single(boc.RootCells);
    }

    [Fact]
    public void FlattenIndexNotReplace()
    {
        CellBuilder builder1 = Cell.BeginCell();
        builder1.StoreInt32(1234567890);

        Cell dataCell = builder1.EndCell();
        PrunedCell prunedCell = PrunedCell.FromHash(dataCell.GetHash(), 1, 1);

        CellBuilder builder2 = Cell.BeginCell();
        builder2.StoreRef(dataCell);
        builder2.StoreRef(prunedCell);

        Cell rootCell = builder2.EndCell();
        BoC boc = rootCell.ToBoC();

        Assert.Equal(dataCell.GetHash(), prunedCell.GetHash());
        Assert.NotEqual(dataCell, prunedCell);
        Assert.Equal(3, boc.NumberOfCells);
    }

    [Fact]
    public void FlattenIndexReplace()
    {
        CellBuilder builder1 = Cell.BeginCell();
        CellBuilder builder2 = Cell.BeginCell();

        builder1.StoreInt32(1234567890);
        builder2.StoreInt32(1234567890);

        Cell dataCell1 = builder1.EndCell();
        Cell dataCell2 = builder2.EndCell();
        CellBuilder builder3 = Cell.BeginCell();
        builder3.StoreRef(dataCell1);
        builder3.StoreRef(dataCell2);

        Cell rootCell = builder3.EndCell();
        BoC boc = rootCell.ToBoC();

        Assert.Equal(dataCell1, dataCell2);
        Assert.Equal(2, boc.NumberOfCells);
    }

    [Fact]
    public void ReuseCellInAnotherBoC()
    {
        string originHex = "B5EE9C7201010301000E000201C002010101FF0200060AAAAA";
        BoC boc = BoC.FromHex(originHex);

        Cell newCell = new(ReadOnlyMemory<byte>.Empty, new[] { boc.RootCells[0] });
        _ = newCell.ToBoC();

        Assert.Equal(originHex, boc.ToString(BytesEncoding.Hex));
    }
}