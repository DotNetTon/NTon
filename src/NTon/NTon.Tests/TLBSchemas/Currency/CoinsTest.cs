using System.Globalization;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;
using NativeUInt128 = System.UInt128;

namespace NTon.Tests.TLBSchemas;

public class CoinsTest : TonIntegerTest<Coins, NativeUInt128>
{
    [Fact]
    public void SetDecimals()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Coins(1) { Decimals = -1 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new Coins(1) { Decimals = Coins.MaxDecimals + 1 });
    }

    [Fact]
    public void ConvertFromCoinsMaxDecimals()
    {
        decimal value = 0.000000000000001M;
        Coins coins = Coins.FromCoins(value, Coins.MaxDecimals);
        AssertCoinsValue(coins, value, 1);

        value = 0.1M;
        coins = Coins.FromCoins(value, Coins.MaxDecimals);
        AssertCoinsValue(coins, value, 100000000000000);

        value = 0.123456789M;
        coins = Coins.FromCoins(value, Coins.MaxDecimals);
        AssertCoinsValue(coins, value, 123456789000000);

        value = 0;
        coins = Coins.FromCoins(value, Coins.MaxDecimals);
        AssertCoinsValue(coins, value, 0);

        value = 1;
        coins = Coins.FromCoins(value, Coins.MaxDecimals);
        AssertCoinsValue(coins, value, 1000000000000000);

        value = 123456789.123456789M;
        coins = Coins.FromCoins(value, Coins.MaxDecimals);
        AssertCoinsValue(coins, value, NativeUInt128.Parse("123456789123456789000000"));
    }

    [Fact]
    public void ConvertFromCoinsZeroDecimals()
    {
        decimal value = 0;
        Coins coins = Coins.FromCoins(value, 0);
        AssertCoinsValue(coins, value, 0);

        value = 1;
        coins = Coins.FromCoins(value, 0);
        AssertCoinsValue(coins, value, 1);

        value = decimal.MaxValue;
        coins = Coins.FromCoins(value, 0);
        AssertCoinsValue(coins, value, (NativeUInt128)decimal.MaxValue);
    }

    [Fact]
    public void ConvertToStringMaxDecimals()
    {
        Assert.Equal("0.000000000000001", new Coins(1, Coins.MaxDecimals).ToString(CoinsFormat.Coin));
        Assert.Equal("0.1", Coins.FromCoins(0.1M, Coins.MaxDecimals).ToString(CoinsFormat.Coin));
        Assert.Equal("0.123456789", Coins.FromCoins(0.123456789M, Coins.MaxDecimals).ToString(CoinsFormat.Coin));
        Assert.Equal("0", Coins.FromCoins(0.00M, Coins.MaxDecimals).ToString(CoinsFormat.Coin));
        Assert.Equal("0", Coins.FromCoins(0, Coins.MaxDecimals).ToString(CoinsFormat.Coin));
        Assert.Equal("1", Coins.FromCoins(1, Coins.MaxDecimals).ToString(CoinsFormat.Coin));
        Assert.Equal("123456789.123456789", Coins.FromCoins(123456789.123456789M, Coins.MaxDecimals).ToString(CoinsFormat.Coin));
    }

    [Fact]
    public void ConvertToStringZeroDecimals()
    {
        Assert.Equal("0", new Coins(0, 0).ToString(CoinsFormat.Coin));
        Assert.Equal("1", new Coins(1, 0).ToString(CoinsFormat.Coin));
        Assert.Equal(
            decimal.MaxValue.ToString(CultureInfo.InvariantCulture),
            new Coins((NativeUInt128)decimal.MaxValue, 0).ToString(CoinsFormat.Coin)
        );
    }

    [Fact]
    public void OverflowDecimals()
    {
        decimal decimalValue = 0.133333333333M;
        Coins coins = Coins.FromCoins(decimalValue, 0);
        AssertCoinsValue(coins, 0, 0);

        decimalValue = 0.133333333333M;
        coins = Coins.FromCoins(decimalValue, 5);
        AssertCoinsValue(coins, 0.13333M, 13333);
    }

    [Fact]
    public void FailedConvert()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Coins.FromCoins(-1.5M));
        Assert.Throws<OverflowException>(() => Coins.FromCoins(decimal.MaxValue));

        Assert.False(Coins.TryFromCoins(-1.5M, out _));
        Assert.False(Coins.TryFromCoins(decimal.MaxValue, out _));
    }

    [Fact]
    public void Serialize()
    {
        byte[] data = [0x80, 0x75, 0xF4, 0x8E, 0x76, 0xE9, 0xF6, 0x06, 0x08];
        int bitsCount = 68;
        NativeUInt128 value = 531223439883591776;
        Coins coins = new(value);

        Assert.Equal(8, coins.LenValue);
        Assert.Equal(value, coins.Value);

        Cell cell = coins.ToCell();
        Assert.Equal(bitsCount, cell.BitsCount);
        Assert.Equal(data, cell.Payload);

        CellSlice slice = cell.BeginParse();
        Coins coinsCompare = new(ref slice);

        Assert.Equal(value, coinsCompare.Value);
        Assert.Equal(coins, coinsCompare);
        Assert.Equal(8, coinsCompare.LenValue);
        Assert.Equal(0, slice.BitsAvailable);
    }
    private static void AssertCoinsValue(Coins coins, decimal decimalValue, NativeUInt128 bigValue)
    {
        Assert.NotEqual(Coins.DefaultDecimals, coins.Decimals);
        Assert.Equal(decimalValue, coins.ToCoins());
        Assert.Equal(bigValue, coins.Value);
    }
}