using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;
using NativeUInt128 = System.UInt128;

namespace NTon.Tests.TLBSchemas;

public class GramsTest : TonIntegerTest<Grams, NativeUInt128>
{
    [Fact]
    public void SetDecimals()
    {
        Assert.Throws<NotSupportedException>(() => new Grams(1) { Decimals = 1 });
    }

    [Fact]
    public void ConvertFromTon()
    {
        decimal value = 0.000000001M;
        Grams grams = Grams.FromCoins(value);
        AssertGramsValue(grams, value, 1);

        value = 0.1M;
        grams = Grams.FromCoins(value);
        AssertGramsValue(grams, value, 100000000);

        value = 0.123456789M;
        grams = Grams.FromCoins(value);
        AssertGramsValue(grams, value, 123456789);

        value = 0;
        grams = Grams.FromCoins(value);
        AssertGramsValue(grams, value, 0);

        value = 1;
        grams = Grams.FromCoins(value);
        AssertGramsValue(grams, value, 1000000000);

        value = 123456789.123456789M;
        grams = Grams.FromCoins(value);
        AssertGramsValue(grams, value, 123456789123456789);

        value = Grams.MaxValueDecimal;
        grams = Grams.FromCoins(value);
        AssertGramsValue(grams, value, NativeUInt128.Parse("79228162514264337593543950335"));
    }

    [Fact]
    public void ConvertToString()
    {
        Assert.Equal("0.000000001", new Grams(1).ToString(CoinsFormat.Coin));
        Assert.Equal("0.1", Grams.FromCoins(0.1M).ToString(CoinsFormat.Coin));
        Assert.Equal("0.123456789", Grams.FromCoins(0.123456789M).ToString(CoinsFormat.Coin));
        Assert.Equal("0", Grams.FromCoins(0.00M).ToString(CoinsFormat.Coin));
        Assert.Equal("0", Grams.FromCoins(0).ToString(CoinsFormat.Coin));
        Assert.Equal("1", Grams.FromCoins(1).ToString(CoinsFormat.Coin));
        Assert.Equal("123456789.123456789", Grams.FromCoins(123456789.123456789M).ToString(CoinsFormat.Coin));
        Assert.Equal("79228162514264337593.543950335", Grams.FromCoins(Grams.MaxValueDecimal).ToString(CoinsFormat.Coin));
    }

    [Fact]
    public void OverflowDecimals()
    {
        decimal doubleValue = 0.133333333333M;
        Grams grams = Grams.FromCoins(doubleValue);

        AssertGramsValue(grams, 0.133333333M, 133333333);
    }

    [Fact]
    public void FailedConvert()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Grams.FromCoins(-1.5M));
        Assert.Throws<ArgumentOutOfRangeException>(() => Grams.FromCoins(decimal.MaxValue));

        Assert.False(Grams.TryFromCoins(-1.5M, out _));
        Assert.False(Grams.TryFromCoins(decimal.MaxValue, out _));
    }

    [Fact]
    public void Serialize()
    {
        byte[] data = [0x80, 0x75, 0xF4, 0x8E, 0x76, 0xE9, 0xF6, 0x06, 0x08];
        int bitsCount = 68;
        NativeUInt128 value = 531223439883591776;
        Grams coins = new(value);

        Assert.Equal(8, coins.LenValue);
        Assert.Equal(value, coins.Value);

        Cell cell = coins.ToCell();
        Assert.Equal(bitsCount, cell.BitsCount);
        Assert.Equal(data, cell.Payload);

        CellSlice slice = cell.BeginParse();
        Grams coinsCompare = new(ref slice);

        Assert.Equal(value, coinsCompare.Value);
        Assert.Equal(coins, coinsCompare);
        Assert.Equal(8, coinsCompare.LenValue);
        Assert.Equal(0, slice.BitsAvailable);
    }
    private static void AssertGramsValue(Grams grams, decimal doubleValue, NativeUInt128 bigValue)
    {
        Assert.Equal(Coins.DefaultDecimals, grams.Decimals);
        Assert.Equal(doubleValue, grams.ToCoins());
        Assert.Equal(bigValue, grams.Value);
    }
}