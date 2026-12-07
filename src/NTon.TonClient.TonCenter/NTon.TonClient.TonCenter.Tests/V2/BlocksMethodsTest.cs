using NTon.TonClient.TonCenter.V2;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class BlocksMethodsTest : BaseTonCenterClientV2Test
{
    [Fact]
    public async Task GetMasterchainInfo()
    {
        HttpHandler.SetupResponse("MasterchainInfo");

        TonCenterMasterchainInfo schema = await Api.GetMasterchainInfo(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/api/v2/getMasterchainInfo");
        AssertSchema.MasterchainInfo(schema);
    }

    [Fact]
    public async Task GetMasterchainBlockSignatures()
    {
        HttpHandler.SetupResponse("BlockSignatures");

        uint seqNo = 30699640;
        TonCenterBlockSignatures schema = await Api.GetMasterchainBlockSignatures(
            seqNo,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/api/v2/getMasterchainBlockSignatures?seqno={seqNo}");
        AssertSchema.BlockSignatures(schema);
    }

    [Fact]
    public async Task GetShards()
    {
        HttpHandler.SetupResponse("Shards");

        uint seqNo = 30699640;
        IReadOnlyList<TonNodeBlockIdExt> schemas = await Api.GetShards(
            seqNo,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/api/v2/getShards?seqno={seqNo}");
        Assert.Single(schemas);
        AssertSchema.BlockRaw(schemas[0]);
    }

    [Fact]
    public async Task GetConsensusBlock()
    {
        HttpHandler.SetupResponse("ConsensusBlock");

        uint seqNo = await Api.GetConsensusBlock(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/api/v2/getConsensusBlock");
        Assert.Equal(30699640U, seqNo);
    }
}