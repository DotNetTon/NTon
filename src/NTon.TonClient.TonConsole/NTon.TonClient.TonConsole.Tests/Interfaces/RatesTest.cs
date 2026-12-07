using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class RatesTest : BaseTonApiClientTest
{
    protected RatesApiInterface ApiInterface { get; }
    public RatesTest() => ApiInterface = Api.Rates;

    [Fact]
    public async Task Rates()
    {
        HttpHandler.SetupResponse("TokenRatesWrapper");
        IReadOnlyDictionary<string, TokenRates> rates = await ApiInterface.Rates(new()
        {
            Tokens = ["ton"],
            Currencies = ["ton", "usd"],
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/rates?tokens=ton&currencies=ton%2cusd");
        Assert.Single(rates);
        AssertSchema.TokenRates(rates["TON"]);
    }

    [Fact]
    public async Task ChartRates()
    {
        HttpHandler.SetupResponse("ChartPoints");
        IReadOnlyList<ChartPoint> rates = await ApiInterface.ChartRates(new()
        {
            Token = AssertSchema.JettonAddress
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/rates/chart?token={AssertSchema.JettonAddress.ToFriendlyString()}");
        Assert.Single(rates);
        AssertSchema.ChartPoint(rates[0]);

        await ApiInterface.ChartRates(new()
        {
            Token = AssertSchema.JettonAddress,
            Currency = "usd",
            StartDate = 1,
            EndDate = 2,
            PointsCount = 3
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/rates/chart?token={AssertSchema.JettonAddress.ToFriendlyString()}&currency=usd&start_date=1&end_date=2&points_count=3");
    }

    [Fact]
    public async Task MarketsRates()
    {
        HttpHandler.SetupResponse("MarketsRates");
        IReadOnlyList<MarketTonRates> rates = await ApiInterface.MarketsRates(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/rates/markets");
        Assert.Single(rates);
        AssertSchema.MarketTonRates(rates[0]);
    }
}