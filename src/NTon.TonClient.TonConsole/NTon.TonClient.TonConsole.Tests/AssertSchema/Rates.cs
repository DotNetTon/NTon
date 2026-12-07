using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void TokenRates(TokenRates schema)
    {
        Assert.Single(schema.Prices);
        Assert.Single(schema.Diff_24h);
        Assert.Single(schema.Diff_7d);
        Assert.Single(schema.Diff_30d);
        Assert.Equal(1.3710752873163712M, schema.Prices["TON"]);
        Assert.Equal("-1.28%", schema.Diff_24h["TON"]);
        Assert.Equal("-2.74%", schema.Diff_7d["TON"]);
        Assert.Equal("-0.56%", schema.Diff_30d["TON"]);
    }
    public static void ChartPoint(ChartPoint schema)
    {
        Assert.Equal(1668436763U, schema.Time);
        Assert.Equal(97.21323234M, schema.Price);
    }
    public static void MarketTonRates(MarketTonRates schema)
    {
        Assert.Equal(1668436763U, schema.LastDateUpdate);
        Assert.Equal("OKX", schema.Market);
        Assert.Equal(5.2M, schema.USDPrice);
    }
}