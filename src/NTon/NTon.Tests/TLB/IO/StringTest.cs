using System.Text;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Tests.CellsTest.IO;

public class StringTest
{
    [Fact]
    public void ConstraintsWrite()
    {
        var ex = Assert.Throws<CellBuilderException>(() => Cell.BeginCell([]).StoreString("1", Encoding.UTF8));
        Assert.Equal("Not enough data. 0 bits are available from the 8 bits requested.", ex.Message);

        ex = Assert.Throws<CellBuilderException>(
            () => Cell.BeginCell([]).StoreString((ReadOnlySpan<char>)"1", Encoding.UTF8)
        );
        Assert.Equal("Not enough data. 0 bits are available from the 8 bits requested.", ex.Message);
    }

    [Fact]
    public void ConstraintsRead()
    {
        var ex1 = Assert.Throws<ArgumentOutOfRangeException>(
            () => Cell.BeginParse([]).LoadString(-1, Encoding.UTF8)
        );
        Assert.Equal(
            "bitsCount ('-1') must be a non-negative value. (Parameter 'bitsCount')" + Environment.NewLine +
            "Actual value was -1.",
            ex1.Message
        );

        var ex2 = Assert.Throws<CellSliceException>(
            () => Cell.BeginParse([]).LoadString(1, Encoding.UTF8)
        );
        Assert.Equal("Not enough data. 0 bits are available from the 1 bits requested.", ex2.Message);
    }

    [Fact]
    public void EmptyString()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreString(string.Empty, Encoding.UTF8);

        Assert.Equal(0, builder.BitsUsed);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);

        Assert.Equal(string.Empty, builder.ToSlice().LoadString(0, Encoding.UTF8));
    }

    [Fact]
    public void NonEmptyString()
    {
        CellBuilder builder = Cell.BeginCell();
        string value = "string";
        int bitsCount = value.Length * BitsHelper.BitsInByte;

        builder.StoreString(value, Encoding.UTF8);

        Assert.Equal(bitsCount, builder.BitsUsed);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);

        Assert.Equal(value, builder.ToSlice().LoadString(bitsCount, Encoding.UTF8));
    }

    [Fact]
    public void MultibyteString()
    {
        CellBuilder builder = Cell.BeginCell();
        byte[] bytes = [.. "Héllo"u8];
        string value = Encoding.UTF8.GetString(bytes);
        int bitsCount = bytes.Length * BitsHelper.BitsInByte;

        Assert.NotEqual(bytes.Length, value.Length);

        builder.StoreString(value, Encoding.UTF8);

        Assert.Equal(bitsCount, builder.BitsUsed);
        Assert.Equal(Cell.MaxRefs, builder.RefsAvailable);

        Assert.Equal(value, builder.ToSlice().LoadString(bitsCount, Encoding.UTF8));
    }
}