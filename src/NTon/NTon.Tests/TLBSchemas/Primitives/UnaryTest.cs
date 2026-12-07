using NTon.Base.TLB;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests.TLBSchemas;

public class UnaryTest
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(10)]
    public void SerializeToCell(int count)
    {
        Unary unary = new(count);
        Cell cell = unary.ToCell();
        CellSlice slice = cell.BeginParse();

        Assert.Equal(count + 1, cell.BitsCount);
        Assert.Equal(cell.BitsCount, unary.GetPayloadSize());
        Assert.Equal(count, new Unary(ref slice).Count);

        slice.EndParse();
    }
}