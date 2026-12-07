using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.Tests.Queries;

public partial class QueriesTest
{
    [Fact]
    public async Task GetBlockProof()
    {
        TonNodeBlockIdExt block1 = new()
        {
            Workchain = Workchain.Masterchain,
            Shard = 1L << 63,
            SeqNo = 1,
            FileHash = Hash.FromBase64("V+XzykEwun4yePZhAEPZk77RbMfMOgS/S4GiJkSKY6s="),
            RootHash = Hash.FromBase64("8GYhhrigd8CwZGrRT59iulLDcgiTYuvOAzFJxugc0Ts=")
        };
        TonNodeBlockIdExt block2 = new()
        {
            Workchain = Workchain.Masterchain,
            Shard = 1L << 63,
            SeqNo = 2,
            FileHash = Hash.FromBase64("2gOSTo8fuMWgA18snVD1RUtTfpU5LvCQWOOQ16Z7w5Y="),
            RootHash = Hash.FromBase64("4bzgnFItQjTVEMYL9c/VHshMJttG9gDIXCzsMQdjKSU=")
        };
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        PartialBlockProof partialBlockProof = await _client.GetBlockProof(new()
        {
            Mode = BlockProofMode.None,
            KnownBlock = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(partialBlockProof.Complete);
        Assert.Equal(info.Last, partialBlockProof.From);
        Assert.Equal(info.Last, partialBlockProof.To);
        Assert.Empty(partialBlockProof.Steps);

        partialBlockProof = await _client.GetBlockProof(new()
        {
            Mode = BlockProofMode.TargetBlock,
            KnownBlock = block2,
            TargetBlock = block1
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(partialBlockProof.Complete);
        Assert.Equal(block2, partialBlockProof.From);
        Assert.Equal(block1, partialBlockProof.To);
        Assert.Single(partialBlockProof.Steps);
        Assert.IsType<BlockLinkBack>(partialBlockProof.Steps[0]);

        partialBlockProof = await _client.GetBlockProof(new()
        {
            Mode = BlockProofMode.TargetBlock,
            KnownBlock = block1,
            TargetBlock = block2
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(partialBlockProof.Complete);
        Assert.Equal(block1, partialBlockProof.From);
        Assert.Equal(block2, partialBlockProof.To);
        Assert.Equal(3, partialBlockProof.Steps.Count);
        Assert.IsType<BlockLinkBack>(partialBlockProof.Steps[0]);
        Assert.IsType<BlockLinkForward>(partialBlockProof.Steps[1]);
        Assert.IsType<BlockLinkBack>(partialBlockProof.Steps[2]);
    }
}