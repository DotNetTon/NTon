using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class JettonsTest : BaseTonApiClientTest
{
    protected JettonsApiInterface ApiInterface { get; }
    public JettonsTest() => ApiInterface = Api.Jettons;

    [Fact]
    public async Task Jettons()
    {
        HttpHandler.SetupResponse("Jettons");
        IReadOnlyList<JettonInfo> jettons = await ApiInterface.Jettons(
            cancellationToken: TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, "/v2/jettons");
        Assert.Single(jettons);
        AssertSchema.JettonInfo(jettons[0]);

        await ApiInterface.Jettons(new()
        {
            Limit = 1,
            Offset = 2,
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, "/v2/jettons?limit=1&offset=2");
    }

    [Fact]
    public async Task Info()
    {
        HttpHandler.SetupResponse("JettonInfo");
        JettonInfo jetton = await ApiInterface.Info(AssertSchema.JettonAddress, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}");
        AssertSchema.JettonInfo(jetton);
    }

    [Fact]
    public async Task InfosByAddresses()
    {
        HttpHandler.SetupResponse("Jettons");
        IReadOnlyList<JettonInfo> jettons = await ApiInterface.InfosByAddresses([
            AssertSchema.Address
        ], TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/jettons/_bulk", "AccountIds");
        Assert.Single(jettons);
        AssertSchema.JettonInfo(jettons[0]);
    }

    [Fact]
    public async Task Holders()
    {
        HttpHandler.SetupResponse("JettonHolders");
        JettonHolders holders = await ApiInterface.Holders(new()
        {
            Address = AssertSchema.JettonAddress
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}/holders");
        Assert.Single(holders.List);
        Assert.Equal(2000U, holders.Total);
        AssertSchema.JettonHolder(holders.List[0]);

        await ApiInterface.Holders(new()
        {
            Address = AssertSchema.JettonAddress,
            Limit = 1,
            Offset = 2,
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, $"/v2/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}/holders?limit=1&offset=2");
    }

    [Fact]
    public async Task TransferPayload()
    {
        HttpHandler.SetupResponse("JettonTransferPayload");
        JettonTransferPayload payload = await ApiInterface.TransferPayload(new()
        {
            Address = AssertSchema.Address,
            JettonAddress = AssertSchema.JettonAddress
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/jettons/{AssertSchema.JettonAddress.ToFriendlyString()}/transfer/{AssertSchema.Address.ToFriendlyString()}/payload");
        AssertSchema.JettonTransferPayload(payload);
    }

    [Fact]
    public async Task Events()
    {
        HttpHandler.SetupResponse("Event");
        TonApiEvent @event = await ApiInterface.Events(new()
        {
            EventId = AssertSchema.EventId
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/events/{AssertSchema.EventId}/jettons");
        AssertSchema.Event(@event);

        await ApiInterface.Events(new()
        {
            EventId = AssertSchema.EventId,
            AcceptLanguage = "ru-RU; q=0.5"
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/events/{AssertSchema.EventId}/jettons",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }
}