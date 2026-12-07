using NTon.Base.TLB.Currency;
using NTon.TLB.Cells;
using NTon.TonClient.TonCenter.V2;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class AccountMethodsTest : BaseTonCenterClientV2Test
{
    [Fact]
    public async Task GetAddressInformation()
    {
        HttpHandler.SetupResponse("RawFullAccountState");

        RawFullAccountState schema = await Api.GetAddressInformation(
            new() { Address = AssertSchema.Address },
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/api/v2/getAddressInformation?address={AssertSchema.Address.ToFriendlyString()}");
        AssertSchema.RawFullAccountState(schema);

        await Api.GetAddressInformation(
            new() { Address = AssertSchema.Address, SeqNo = 1234567890 },
            TestContext.Current.CancellationToken
        );

        AssertRequest(
            HttpMethod.Get,
            $"/api/v2/getAddressInformation?address={AssertSchema.Address.ToFriendlyString()}&seqno=1234567890"
        );
    }

    [Fact]
    public async Task GetShardAccountCell()
    {
        HttpHandler.SetupResponse("ShardAccountCell");

        Cell? cell = await Api.GetShardAccountCell(
            new() { Address = AssertSchema.Address },
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/api/v2/getShardAccountCell?address={AssertSchema.Address.ToFriendlyString()}");
        Assert.NotNull(cell);
        Assert.Equal(320, cell.BitsCount);

        await Api.GetShardAccountCell(
            new() { Address = AssertSchema.Address, SeqNo = 1234567890 },
            TestContext.Current.CancellationToken
        );

        AssertRequest(
            HttpMethod.Get,
            $"/api/v2/getShardAccountCell?address={AssertSchema.Address.ToFriendlyString()}&seqno=1234567890"
        );
    }

    [Fact]
    public async Task GetAddressBalance()
    {
        HttpHandler.SetupResponse("AddressBalance");

        Grams schema = await Api.GetAddressBalance(
            new() { Address = AssertSchema.Address },
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/api/v2/getAddressBalance?address={AssertSchema.Address.ToFriendlyString()}");
        Assert.NotNull(schema);
        Assert.Equal(new Grams(1234567890), schema);

        await Api.GetAddressBalance(
            new() { Address = AssertSchema.Address, SeqNo = 1234567890 },
            TestContext.Current.CancellationToken
        );

        AssertRequest(
            HttpMethod.Get,
            $"/api/v2/getAddressBalance?address={AssertSchema.Address.ToFriendlyString()}&seqno=1234567890"
        );
    }

    [Fact]
    public async Task GetAddressState()
    {
        HttpHandler.SetupResponse("AddressState");

        TonCenterAccountState schema = await Api.GetAddressState(
            new() { Address = AssertSchema.Address },
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/api/v2/getAddressState?address={AssertSchema.Address.ToFriendlyString()}");
        Assert.Equal(TonCenterAccountState.Active, schema);

        await Api.GetAddressState(
            new() { Address = AssertSchema.Address, SeqNo = 1234567890 },
            TestContext.Current.CancellationToken
        );

        AssertRequest(
            HttpMethod.Get,
            $"/api/v2/getAddressState?address={AssertSchema.Address.ToFriendlyString()}&seqno=1234567890"
        );
    }
}