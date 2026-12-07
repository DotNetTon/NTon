using NTon.Base.TLB.Config;
using NTon.TLB.Cells;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class GetConfigMethodsTest : BaseTonCenterClientV2Test
{
    public static string ElectorAddressString => "Ef8zMzMzMzMzMzMzMzMzMzMzMzMzMzMzMzMzMzMzMzMzM0vF";

    [Fact]
    public async Task GetConfigParam()
    {
        HttpHandler.SetupResponse("GetConfigParam");

        Cell cell = await Api.GetConfigParam(new()
        {
            ConfigId = 1
        }, TestContext.Current.CancellationToken);
        ElectorAddress electorAddress = cell.Load<ElectorAddress>();

        AssertRequest(HttpMethod.Get, "/api/v2/getConfigParam?config_id=1");
        Assert.Equal(ElectorAddressString, electorAddress.ToFriendlyString());

        await Api.GetConfigParam(new()
        {
            ConfigId = 1,
            SeqNo = 10,
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/api/v2/getConfigParam?config_id=1&seqno=10");
    }

    [Fact]
    public async Task GetNonExistConfigParam()
    {
        HttpHandler.SetupResponse("GetConfigParamEmpty");

        TonCenterException ex = await Assert.ThrowsAsync<TonCenterException>(() => Api.GetConfigParam(new()
        {
            ConfigId = 1
        }, TestContext.Current.CancellationToken));
        Assert.Equal(
            "The config parameter with ID '1' does not exist in the blockchain config.",
            ex.Message
        );
    }

    [Fact]
    public async Task GetConfigAll()
    {
        HttpHandler.SetupResponse("GetConfigAll");

        Cell cell = await Api.GetConfigAll(null, TestContext.Current.CancellationToken);
        BlockchainConfig config = cell.Load<BlockchainConfig>();
        ElectorAddress electorAddress = config.GetParam<ElectorAddress>();

        AssertRequest(HttpMethod.Get, "/api/v2/getConfigAll");
        Assert.Equal(ElectorAddressString, electorAddress.ToFriendlyString());

        await Api.GetConfigAll(10, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, "/api/v2/getConfigAll?seqno=10");
    }
}