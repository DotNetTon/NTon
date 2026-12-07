using NTon.TLB;
using NTon.TLB.Cells;
using Xunit.Sdk;

namespace NTon.Tests.CellsTest.IO;

public class RefsTest
{
    private static Cell Cell { get; } 
    static RefsTest()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreRef(Cell.Empty);

        Cell = builder.EndCell();
    }

    [Fact]
    public void ConstraintsWrite()
    {
        var ex1 = Assert.Throws<CellBuilderException>(() => GetFullBuilder().StoreRef(Cell));
        Assert.Equal($"The maximum number ({Cell.MaxRefs}) of references has already been reached.", ex1.Message);

        var ex2 = Assert.Throws<CellBuilderException>(() =>
        {
            CellBuilder builder = GetFullBuilder();
            builder.EndCell();
            builder.StoreRef(Cell);
        });
        Assert.Equal("The cell has already been built. Data storing is not possible.", ex2.Message);
    }

    [Fact]
    public void ConstraintsRead()
    {
        CellSlice slice = GetFullBuilder().EndCell().BeginParse();

        try
        {
            slice.SkipRefs(-1);
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Assert.Equal(
                $"refsCount ('-1') must be a non-negative value. (Parameter 'refsCount'){Environment.NewLine}" +
                "Actual value was -1.",
                ex.Message
            );
        }

        try
        {
            slice.SkipRefs(Cell.MaxRefs + 1);
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException ex)
        {
            Assert.Equal($"The maximum number ({Cell.MaxRefs}) of references has already been reached.", ex.Message);
        }

        for (int i = 0; i < Cell.MaxRefs / 2; i++)
        {
            slice.LoadRef();
            Assert.True(slice.TryLoadRef(out _));
        }

        try
        {
            slice.LoadRef();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException ex)
        {
            Assert.Equal($"The maximum number ({Cell.MaxRefs}) of references has already been reached.", ex.Message);
        }

        Assert.False(slice.TryLoadRef(out _));
    }

    [Fact]
    public void One()
    {
        CellBuilder builder = Cell.BeginCell();

        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);

        // write
        builder.StoreRef(Cell);

        Assert.Equal(Cell.MaxRefs - 1, builder.RefsAvailable);
        Assert.Equal(1, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);

        Cell cell = builder.EndCell();
        Assert.Equal(1, cell.Refs.Count);

        // read
        CellSlice slice = cell.BeginParse();

        Assert.Equal(1, slice.RefsAvailable);
        Assert.Equal(0, slice.RefIndex);
        Assert.Equal(1, slice.RefsCount);

        Assert.Equal(Cell, slice.LoadRef());
        Assert.Equal(0, slice.RefsAvailable);
        Assert.Equal(1, slice.RefIndex);
        Assert.Equal(1, slice.RefsCount);

        slice = cell.BeginParse();

        Assert.True(slice.TryLoadRef(out Cell? readedCell));
        Assert.Equal(Cell, readedCell);
        Assert.Equal(0, slice.RefsAvailable);
        Assert.Equal(1, slice.RefIndex);
        Assert.Equal(1, slice.RefsCount);
    }

    [Fact]
    public void All()
    {
        CellBuilder builder = Cell.BeginCell();

        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);
        Assert.Equal(0, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);

        // write
        for (int i = 0; i < Cell.MaxRefs; i++)
            builder.StoreRef(Cell);

        Assert.Equal(0, builder.RefsAvailable);
        Assert.Equal(Cell.MaxRefs, builder.RefIndex);
        Assert.Equal(Cell.MaxRefs, builder.RefsCount);

        Cell cell = builder.EndCell();
        Assert.Equal(Cell.MaxRefs, cell.Refs.Count);

        // read
        CellSlice slice = cell.BeginParse();

        Assert.Equal(Cell.MaxRefs, slice.RefsAvailable);
        Assert.Equal(0, slice.RefIndex);
        Assert.Equal(Cell.MaxRefs, slice.RefsCount);

        Assert.Equal(Cell, slice.LoadRef());
        Assert.Equal(Cell.MaxRefs - 1, slice.RefsAvailable);
        Assert.Equal(1, slice.RefIndex);
        Assert.Equal(Cell.MaxRefs, slice.RefsCount);

        slice = cell.BeginParse();

        Assert.True(slice.TryLoadRef(out Cell? readedCell));
        Assert.Equal(Cell, readedCell);
        Assert.Equal(Cell.MaxRefs - 1, slice.RefsAvailable);
        Assert.Equal(1, slice.RefIndex);
        Assert.Equal(Cell.MaxRefs, slice.RefsCount);
    }

    [Fact]
    public void SkipRef()
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        for (int i = 0; i < Cell.MaxRefs; i++)
            builder.StoreRef(Cell);

        Cell cell = builder.EndCell();
        Assert.Equal(Cell.MaxRefs, cell.Refs.Count);

        // read
        CellSlice slice = cell.BeginParse();

        slice.SkipRefs();
        Assert.Equal(Cell.MaxRefs - 1, slice.RefsAvailable);

        slice.SkipRefs(3);
        Assert.Equal(0, slice.RefsAvailable);
    }

    [Fact]
    public void EndParseException()
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        builder.StoreRef(Cell);
        Cell cell = builder.EndCell();

        // read
        CellSliceException ex = Assert.Throws<CellSliceException>(() => cell.BeginParse().EndParse());
        Assert.Equal($"Not all cells are loaded. {cell.Refs.Count} cells left.", ex.Message);
    }
    private static CellBuilder GetFullBuilder()
    {
        CellBuilder builder = Cell.BeginCell();

        for (int i = 0; i < Cell.MaxRefs; i++)
            builder.StoreRef(Cell);

        return builder;
    }
}