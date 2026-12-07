using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class NftTest : BaseTonApiClientTest
{
    protected NftApiInterface ApiInterface { get; }
    public NftTest() => ApiInterface = Api.Nft;

    [Fact]
    public async Task AccountHistory()
    {
        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.AccountHistory(new()
        {
            Address = AssertSchema.Address,
            Limit = 100
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/nfts/history?limit=100");
        AssertSchema.AccountEvents(events);

        await ApiInterface.AccountHistory(new()
        {
            Address = AssertSchema.Address,
            Limit = 100,
            AcceptLanguage = "ru-RU; q=0.5",
            BeforeLt = 1,
            StartDate = 2,
            EndDate = 3
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/accounts/{AssertSchema.Address.ToFriendlyString()}/nfts/history?limit=100&before_lt=1&start_date=2&end_date=3",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task Collections()
    {
        HttpHandler.SetupResponse("NftCollections");
        IReadOnlyList<TonApiNftCollection> collections = await ApiInterface.Collections(
            cancellationToken: TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, "/v2/nfts/collections");
        Assert.Single(collections);
        AssertSchema.NftCollection(collections[0]);

        await ApiInterface.Collections(new()
        {
            Limit = 1,
            Offset = 2,
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, "/v2/nfts/collections?limit=1&offset=2");
    }

    [Fact]
    public async Task Collection()
    {
        HttpHandler.SetupResponse("NftCollection");
        TonApiNftCollection collection = await ApiInterface.Collection(
            AssertSchema.JettonAddress,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/nfts/collections/{AssertSchema.JettonAddress.ToFriendlyString()}");
        AssertSchema.NftCollection(collection);
    }

    [Fact]
    public async Task CollectionByAddresses()
    {
        HttpHandler.SetupResponse("NftCollections");
        IReadOnlyList<TonApiNftCollection> collections = await ApiInterface.CollectionByAddresses([
            AssertSchema.Address
        ], TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/nfts/collections/_bulk", "AccountIds");
        Assert.Single(collections);
        AssertSchema.NftCollection(collections[0]);
    }

    [Fact]
    public async Task ItemsFromCollection()
    {
        HttpHandler.SetupResponse("NftItems");
        IReadOnlyList<TonApiNftItem> items = await ApiInterface.ItemsFromCollection(new()
        {
            Address = AssertSchema.JettonAddress
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/nfts/collections/{AssertSchema.JettonAddress.ToFriendlyString()}/items");
        Assert.Single(items);
        AssertSchema.NftItem(items[0]);

        await ApiInterface.ItemsFromCollection(new()
        {
            Address = AssertSchema.JettonAddress,
            Limit = 1,
            Offset = 2,
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, $"/v2/nfts/collections/{AssertSchema.JettonAddress.ToFriendlyString()}/items?limit=1&offset=2");
    }

    [Fact]
    public async Task ItemsByAddresses()
    {
        HttpHandler.SetupResponse("NftItems");
        IReadOnlyList<TonApiNftItem> items = await ApiInterface.ItemsByAddresses([
            AssertSchema.Address
        ], TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/nfts/_bulk", "AccountIds");
        Assert.Single(items);
        AssertSchema.NftItem(items[0]);
    }

    [Fact]
    public async Task ItemByAddress()
    {
        HttpHandler.SetupResponse("NftItem");
        TonApiNftItem item = await ApiInterface.ItemByAddress(
            AssertSchema.JettonAddress,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/nfts/{AssertSchema.JettonAddress.ToFriendlyString()}");
        AssertSchema.NftItem(item);
    }

    [Fact]
    public async Task HistoryById()
    {
        HttpHandler.SetupResponse("AccountEvents");
        AccountEvents events = await ApiInterface.HistoryById(new()
        {
            Address = AssertSchema.Address,
            Limit = 100
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/nfts/{AssertSchema.Address.ToFriendlyString()}/history?limit=100");
        AssertSchema.AccountEvents(events);

        await ApiInterface.HistoryById(new()
        {
            Address = AssertSchema.Address,
            Limit = 100,
            AcceptLanguage = "ru-RU; q=0.5",
            BeforeLt = 1,
            StartDate = 2,
            EndDate = 3
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/nfts/{AssertSchema.Address.ToFriendlyString()}/history?limit=100&before_lt=1&start_date=2&end_date=3",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }
}