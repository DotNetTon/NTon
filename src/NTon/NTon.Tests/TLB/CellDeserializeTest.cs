using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;

namespace NTon.Tests.CellsTest;

public class CellDeserializeTest
{
    [Fact]
    public void Test1()
    {
        byte[] bytes = [0x02, 0x01, 0xC0, 0x02, 0x01];
        BoCReader reader = new(bytes);
        CellMetaData cellInfo = new(ref reader, new Cell[4], 0, 1);

        Assert.Equal(2, cellInfo.Refs.Count);
        Assert.False(cellInfo.IsExotic);
        Assert.False(cellInfo.HasHashes);
        Assert.Equal(0, cellInfo.LevelMask.Mask);
        Assert.True(cellInfo.IsAugmented);
        Assert.Equal(1, cellInfo.BitsCount);
        Assert.True(cellInfo.Payload.Span.SequenceEqual(new byte[] { 0xC0 }));
    }

    [Fact]
    public void Test2()
    {
        byte[] bytes = [0x01, 0x01, 0xFF, 0x02];
        BoCReader reader = new(bytes);
        CellMetaData cellInfo = new(ref reader, new Cell[4], 0, 1);

        Assert.Equal(1, cellInfo.Refs.Count);
        Assert.False(cellInfo.IsExotic);
        Assert.False(cellInfo.HasHashes);
        Assert.Equal(0, cellInfo.LevelMask.Mask);
        Assert.True(cellInfo.IsAugmented);
        Assert.Equal(7, cellInfo.BitsCount);
        Assert.True(cellInfo.Payload.Span.SequenceEqual(new byte[] { 0xFF }));
    }

    [Fact]
    public void Test3()
    {
        byte[] bytes = [0x00, 0x06, 0x0A, 0xAA, 0xAA];
        BoCReader reader = new(bytes);
        CellMetaData cellInfo = new(ref reader, [], 0, 1);

        Assert.Equal(0, cellInfo.Refs.Count);
        Assert.False(cellInfo.IsExotic);
        Assert.False(cellInfo.HasHashes);
        Assert.Equal(0, cellInfo.LevelMask.Mask);
        Assert.False(cellInfo.IsAugmented);
        Assert.Equal(24, cellInfo.BitsCount);
        Assert.True(cellInfo.Payload.Span.SequenceEqual(new byte[] { 0x0A, 0xAA, 0xAA }));
    }
}