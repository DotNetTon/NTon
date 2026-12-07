using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;

namespace NTon.Tests.CellsTest;

public class CellSerializeTest
{
    [Fact]
    public void Test()
    {
        byte[] bytes = Convert.FromHexString("0201C00000");
        CellBuilder builder = Cell.BeginCell();
        builder.StoreBit(true);
        builder.StoreRef(Cell.Empty);
        builder.StoreRef(Cell.Empty);

        Cell cell = builder.EndCell();

        Assert.Equal(2, cell.Refs.Count);
        Assert.False(cell.IsExotic);
        Assert.False(cell.HasHashes);
        Assert.Equal(0, cell.LevelMask.Mask);
        Assert.True(cell.IsAugmented);
        Assert.Equal(1, cell.BitsCount);
        Assert.Equal(5, cell.GetSerializedSize(1));

        byte[] data = new byte[cell.GetSerializedSize(1)];
        BoCWriter writer = new(data);
        cell.Serialize(ref writer, 1);

        Assert.True(data.SequenceEqual(bytes));
    }
}