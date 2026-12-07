using Moq;
using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode.Tests.Shards;

public class MasterchainProcessorTest : ShardProcessorTest<MasterchainProcessor>
{
    private readonly Mock<ISignatureSetValidator> _signatureSetValidatorMock = new();
    protected override MasterchainProcessor CreateShardProcessor()
    {
        TonNodeBlockIdExt lastBlock = new()
        {
            Workchain = Workchain.Masterchain,
            Shard = 1L << 63,
            SeqNo = LastBlockSeqNo,
            RootHash = Hash.CreateRandom(),
            FileHash = Hash.CreateRandom()
        };

        return new MasterchainProcessor(
            lastBlock,
            BlockchainConfig,
            BlockSourceFactoryMock.Object,
            _signatureSetValidatorMock.Object
        );
    }

    [Theory]
    [InlineData(LastBlockSeqNo)]
    [InlineData(LastBlockSeqNo - 1)]
    public void SkipOldBlock(uint seqNo)
    {
        IBlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, new());

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);

        Assert.Equal(LastBlock, ShardProcessor.LastBlock);
        Assert.True(ShardProcessor.ProcessedBlocks.IsEmpty);
        Assert.Empty(ShardProcessor.PendingBlocks);
    }

    /// <summary>
    /// All incoming broadcasts with sequence number greater than the last block
    /// will be collected and pushed in pending block collection.
    /// </summary>
    /// <param name="seqNo">The sequence number of the block broadcast.</param>
    [Theory]
    [InlineData(LastBlockSeqNo + 2)]
    [InlineData(LastBlockSeqNo + 100)]
    public void TooNewBroadcast(uint seqNo)
    {
        IBlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, new());

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
        ShardProcessor.ProcessBlockBroadcast(blockBroadcast); // try duplicate

        Assert.Equal(LastBlock, ShardProcessor.LastBlock);
        Assert.True(ShardProcessor.ProcessedBlocks.IsEmpty);
        Assert.Single(ShardProcessor.PendingBlocks);
        Assert.True(ShardProcessor.PendingBlocks.TryGetValue(seqNo, out BlockData? pendingBlock));
        Assert.Equal(blockBroadcast.Id, pendingBlock.Id);
        Assert.Equal(blockBroadcast.Data, pendingBlock.Block);
        Assert.Equal(blockBroadcast.Signatures, pendingBlock.Signatures);
    }

    [Fact]
    public void WrongBlockRootHash()
    {
        uint seqNo = LastBlock.SeqNo + 1;
        BlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, LastBlock);
        IBlockBroadcast wrongBlockBroadcast = blockBroadcast with
        {
            Id = blockBroadcast.Id with { RootHash = Hash.CreateRandom() }
        };

        var ex = Assert.Throws<BlockValidationException>(() => ShardProcessor.ProcessBlockBroadcast(wrongBlockBroadcast));
        Assert.Equal(
            $"Block '{nameof(IBlockIdExt.RootHash)}' mismatch. " +
            $"Excepted: '{wrongBlockBroadcast.Id.RootHash.ToString(BytesEncoding.Base64)}'. " +
            $"Actual: '{blockBroadcast.Data.Value.GetHash().ToString(BytesEncoding.Base64)}'.",
            ex.Message
        );
        Assert.Equal(LastBlock, ShardProcessor.LastBlock);
        Assert.True(ShardProcessor.ProcessedBlocks.IsEmpty);
        Assert.Empty(ShardProcessor.PendingBlocks);
    }

    [Fact]
    public void FailedSignatureVerification()
    {
        _signatureSetValidatorMock.Setup(x => x.VerifySignatures(
            It.IsAny<ISignatureSet>(),
            It.IsAny<IBlockIdExt>()
        )).Throws(new SignatureSetException(nameof(SignatureSetException)));

        uint seqNo = LastBlock.SeqNo + 1;
        IBlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, LastBlock);

        var ex = Assert.Throws<SignatureSetException>(() => ShardProcessor.ProcessBlockBroadcast(blockBroadcast));
        Assert.Equal(nameof(SignatureSetException), ex.Message);
        Assert.Equal(LastBlock, ShardProcessor.LastBlock);
        Assert.True(ShardProcessor.ProcessedBlocks.IsEmpty);
        Assert.Empty(ShardProcessor.PendingBlocks);
        _signatureSetValidatorMock.Verify(x => x.VerifySignatures(
            blockBroadcast.Signatures,
            blockBroadcast.Id
        ));
    }

    [Fact]
    public void NextBlock()
    {
        uint seqNo = LastBlock.SeqNo + 1;
        IBlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, LastBlock);

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);

        Assert.Equal(blockBroadcast.Id, ShardProcessor.LastBlock);
        Assert.Equal(1, ShardProcessor.ProcessedBlocks.Count);
        Assert.True(ShardProcessor.ProcessedBlocks.TryGetValue(seqNo, out BlockData? blockData));
        Assert.Equal(blockBroadcast.Data, blockData.Block);
        Assert.Empty(ShardProcessor.PendingBlocks);
        _signatureSetValidatorMock.Verify(x => x.VerifySignatures(
            blockBroadcast.Signatures,
            blockBroadcast.Id
        ));
    }

    /*[Fact]
    public void Gap()
    {
        uint seqNo = 3;
        TonNodeBlockIdExt lastKnownBlock = ShardProcessor.LastBlock;
        BlockBroadcast blockBroadcast = CreateBroadcast(seqNo);

        ShardProcessor.PostBroadcast(blockBroadcast);
        Assert.NotNull(ShardProcessor.LastBlock);
        Assert.Equal(1U, ShardProcessor.LastBlock.SeqNo);
        _blockRequesterMock.Verify(x => x.RequestBlockAsync(lastKnownBlock, It.IsAny<CancellationToken>()));
    }*/
    protected override async ValueTask DisposeAsyncCore()
    {
        _signatureSetValidatorMock.VerifyNoOtherCalls();
        await base.DisposeAsyncCore();
    }
}