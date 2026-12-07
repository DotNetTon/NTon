using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class InscriptionsTest : BaseTonApiClientTest
{
    protected InscriptionsApiInterface ApiInterface { get; }
    public InscriptionsTest() => ApiInterface = Api.Inscriptions;

    [Fact]
    public async Task AccountInscriptions()
    {
        HttpHandler.SetupResponse("InscriptionBalances");
        IReadOnlyList<InscriptionBalance> balances = await ApiInterface.AccountInscriptions(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/experimental/accounts/{AssertSchema.Address.ToFriendlyString()}/inscriptions");
        Assert.Single(balances);
        AssertSchema.InscriptionBalance(balances[0]);

        await ApiInterface.AccountInscriptions(new()
        {
            Address = AssertSchema.Address,
            Limit = 1,
            Offset = 2
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, $"/v2/experimental/accounts/{AssertSchema.Address.ToFriendlyString()}/inscriptions?limit=1&offset=2");
    }

    [Fact]
    public async Task AccountInscriptionsHistory()
    {
        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.AccountInscriptionsHistory(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/experimental/accounts/{AssertSchema.Address.ToFriendlyString()}/inscriptions/history");
        AssertSchema.AccountEvents(events);

        await ApiInterface.AccountInscriptionsHistory(new()
        {
            Address = AssertSchema.Address,
            AcceptLanguage = "ru-RU; q=0.5",
            BeforeLt = 1,
            Limit = 100
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/experimental/accounts/{AssertSchema.Address.ToFriendlyString()}/inscriptions/history?before_lt=1&limit=100",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task AccountInscriptionsHistoryByTicker()
    {
        string ticker = "nano";

        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.AccountInscriptionsHistoryByTicker(new()
        {
            Address = AssertSchema.Address,
            Ticker = ticker
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/experimental/accounts/{AssertSchema.Address.ToFriendlyString()}/inscriptions/{ticker}/history");
        AssertSchema.AccountEvents(events);

        await ApiInterface.AccountInscriptionsHistoryByTicker(new()
        {
            Address = AssertSchema.Address,
            Ticker = ticker,
            AcceptLanguage = "ru-RU; q=0.5",
            BeforeLt = 1,
            Limit = 100
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/experimental/accounts/{AssertSchema.Address.ToFriendlyString()}/inscriptions/{ticker}/history?before_lt=1&limit=100",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task InscriptionOpTemplate()
    {
        string ticker = "nano";

        HttpHandler.SetupResponse("InscriptionOpTemplate");
        InscriptionOpTemplate inscriptionOpTemplate = await ApiInterface.InscriptionOpTemplate(new()
        {
            Type = InscriptionType.Ton20,
            Operation = "transfer",
            Amount = Coins.OneNano,
            Ticker = ticker,
            Who = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/experimental/inscriptions/op-template?type=ton20&operation=transfer&amount=1&ticker={ticker}&who={AssertSchema.Address.ToFriendlyString()}");
        AssertSchema.InscriptionOpTemplate(inscriptionOpTemplate);

        await ApiInterface.InscriptionOpTemplate(new()
        {
            Type = InscriptionType.Ton20,
            Destination = AssertSchema.JettonAddress,
            Comment = "comment",
            Operation = "transfer",
            Amount = Coins.OneNano,
            Ticker = ticker,
            Who = AssertSchema.Address
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/experimental/inscriptions/op-template?type=ton20&operation=transfer&amount=1&ticker={ticker}&who={AssertSchema.Address.ToFriendlyString()}&destination={AssertSchema.JettonAddress.ToFriendlyString()}&comment=comment"
        );
    }
}