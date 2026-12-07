using System.Runtime.CompilerServices;
using NTon.TLB.Cells;

namespace NTon.Tests.CellsTest;

public class CellRefsTest
{
    [Theory]
    [MemberData(nameof(EmptyData))]
    public void Empty(CellRefs cellRefs)
    {
        Assert.Equal(0, cellRefs.Count);
        Assert.Equal(0, cellRefs.Span.Length);

        for (int i = 0; i < Cell.MaxRefs; i++)
            Assert.Throws<ArgumentOutOfRangeException>(() => cellRefs[i]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void CreateFromSpan(int count)
    {
        Span<Cell> cellArray = new Cell[count];

        for (int i = 0; i < count; i++)
            cellArray[i] = new(new [] { (byte)i });

        CellRefs cellRefs = new(cellArray);

        Assert.Equal(count, cellRefs.Count);
        Assert.Equal(count, cellRefs.Span.Length);

        for (int i = 0; i < count; i++)
            Assert.Equal(cellArray[i], cellRefs[i]);

        for (int i = count; i < Cell.MaxRefs; i++)
            Assert.Throws<ArgumentOutOfRangeException>(() => cellRefs[i]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void CreateFromArray(int count)
    {
        InlineArray4<Cell> cellArray = new();

        for (int i = 0; i < count; i++)
            cellArray[i] = new(new [] { (byte)i });

        CellRefs cellRefs = new(cellArray, count);

        Assert.Equal(count, cellRefs.Count);
        Assert.Equal(count, cellRefs.Span.Length);

        for (int i = 0; i < count; i++)
            Assert.Equal(cellArray[i], cellRefs[i]);

        for (int i = count; i < Cell.MaxRefs; i++)
            Assert.Throws<ArgumentOutOfRangeException>(() => cellRefs[i]);
    }

    [Fact]
    public void OutOfRangeMaxRefs()
    {
        CellRefs cellRefs = default;
        Assert.Throws<ArgumentOutOfRangeException>(() => cellRefs[Cell.MaxRefs]);
    }

    [Fact]
    public void SetRefs()
    {
        Cell[] cellArray = [
            new(new byte[] { 0x00 }),
            new(new byte[] { 0x01 }),
            new(new byte[] { 0x02 }),
            new(new byte[] { 0x03 }),
        ];
        CellRefs cellRefs = new(new(), cellArray.Length);
        Span<Cell> span = cellRefs.GetSpan();

        Assert.Equal(Cell.MaxRefs, cellRefs.Count);
        Assert.Equal(Cell.MaxRefs, cellRefs.Span.Length);

        for (int i = 0; i < Cell.MaxRefs; i++)
            span[i] = cellArray[i];

        for (int i = 0; i < Cell.MaxRefs; i++)
            Assert.Equal(cellArray[i], cellRefs[i]);
    }

    [Fact]
    public void SetRefsInObject()
    {
        Cell[] cellArray = [
            new(new byte[] { 0x00 }),
            new(new byte[] { 0x01 }),
            new(new byte[] { 0x02 }),
            new(new byte[] { 0x03 }),
        ];
        CellRefsHolder holder = new(cellArray.Length);
        Span<Cell> span = holder.Refs.GetSpan();

        Assert.Equal(Cell.MaxRefs, holder.Refs.Count);
        Assert.Equal(Cell.MaxRefs, holder.Refs.Span.Length);

        for (int i = 0; i < Cell.MaxRefs; i++)
            span[i] = cellArray[i];

        for (int i = 0; i < Cell.MaxRefs; i++)
            Assert.Equal(cellArray[i], holder.Refs[i]);
    }
    public static IEnumerable<object[]> EmptyData()
    {
        return
        [
            [default(CellRefs)],
            [new CellRefs(new(), 0)]
        ];
    }
    private class CellRefsHolder(int capacity)
    {
        public readonly CellRefs Refs = new(new(), capacity);
    }
}