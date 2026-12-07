using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class DnsTest : BaseTonApiClientTest
{
    protected DnsApiInterface ApiInterface { get; }
    public DnsTest() => ApiInterface = Api.Dns;

    [Fact]
    public async Task Info()
    {
        HttpHandler.SetupResponse("DomainInfo");
        DomainInfo info = await ApiInterface.Info(AssertSchema.DomainName, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/dns/{AssertSchema.DomainName}");
        AssertSchema.DomainInfo(info);
    }

    [Fact]
    public async Task Resolve()
    {
        HttpHandler.SetupResponse("DnsRecord");
        DnsRecord record = await ApiInterface.Resolve(AssertSchema.DomainName, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/dns/{AssertSchema.DomainName}/resolve");
        AssertSchema.DnsRecord(record);
    }

    [Fact]
    public async Task DomainBids()
    {
        HttpHandler.SetupResponse("DomainBids");
        IReadOnlyList<DomainBid> bids = await ApiInterface.DomainBids(
            AssertSchema.DomainName,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/dns/{AssertSchema.DomainName}/bids");
        Assert.Single(bids);
        AssertSchema.DomainBid(bids[0]);
    }

    [Fact]
    public async Task AllAuctions()
    {
        HttpHandler.SetupResponse("Auctions");
        TonApiAuctions auctions = await ApiInterface.AllAuctions(
            cancellationToken: TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, "/v2/dns/auctions");
        AssertSchema.Auctions(auctions);

        await ApiInterface.AllAuctions("ton", TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, "/v2/dns/auctions?tld=ton");
    }
}