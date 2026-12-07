using Moq;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.Shards;

public class ShardchainProcessorTest : ShardProcessorTest<ShardchainProcessor>
{
    protected override ShardchainProcessor CreateShardProcessor()
    {
        TonNodeBlockIdExt lastBlock = new()
        {
            Workchain = Workchain.Basechain,
            Shard = 1L << 63,
            SeqNo = LastBlockSeqNo,
            RootHash = Hash.CreateRandom(),
            FileHash = Hash.CreateRandom()
        };

        return new ShardchainProcessor(
            lastBlock,
            BlockchainConfig,
            BlockSourceFactoryMock.Object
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
    [InlineData(LastBlockSeqNo + 1)]
    [InlineData(LastBlockSeqNo + 2)]
    [InlineData(LastBlockSeqNo + 100)]
    public void CollectAllBroadcasts(uint seqNo)
    {
        IBlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, LastBlock);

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

    /// <summary>
    /// Process finalized block when all necessary blocks exist in pending blocks collection.
    /// </summary>
    /// <param name="pendingBlocksSeqNo">The list of sequence numbers of pending blocks.</param>
    [Theory]
    [MemberData(nameof(PendingBlocksData))]
    public async Task AllBlocksExist(uint[] pendingBlocksSeqNo)
    {
        TonNodeBlockIdExt lastShardBlock = LastBlock;
        Dictionary<uint, IBlockBroadcast> pendingBroadcasts = new();

        while (pendingBroadcasts.Count < pendingBlocksSeqNo.Length)
        {
            uint seqNo = lastShardBlock.SeqNo + 1;
            IBlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, lastShardBlock);

            pendingBroadcasts.Add(seqNo, blockBroadcast);
            lastShardBlock = blockBroadcast.Id;
        }

        foreach (uint seqNo in pendingBlocksSeqNo)
        {
            if (!pendingBroadcasts.TryGetValue(seqNo, out IBlockBroadcast? blockBroadcast))
                Assert.Fail($"Block with seqno '{seqNo}' does not exist");

            ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
        }

        Assert.Equal(pendingBlocksSeqNo.Length, ShardProcessor.PendingBlocks.Count);

        await ShardProcessor.ProcessFinalizedBlock(lastShardBlock);

        Assert.Equal(lastShardBlock, ShardProcessor.LastBlock);
        Assert.Equal(pendingBlocksSeqNo.Length, ShardProcessor.ProcessedBlocks.Count);
        Assert.Empty(ShardProcessor.PendingBlocks);
    }

    /// <summary>
    /// Process finalized block when one of a necessary block NOT exist in pending blocks collection.
    /// </summary>
    /// <remarks>
    /// Missing block will be downloaded from network.
    /// </remarks>
    [Fact]
    public async Task HasMissingBlocks()
    {
        uint seqNo = LastBlock.SeqNo + 1;
        BlockData blockData = CreateBlockData(CreateBlock(seqNo, ShardIdent, new()));

        BlockSourceMocks[ShardProcessor.ShardId]
            .Setup(x => x.RequestBlockAsync(
                It.IsAny<TonNodeBlockIdExt>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(new TonNodeDataFull(blockData));

        await ShardProcessor.ProcessFinalizedBlock(blockData.Id);

        Assert.Equal(blockData.Id, ShardProcessor.LastBlock);
        Assert.Equal(1, ShardProcessor.ProcessedBlocks.Count);
        Assert.Equal(blockData.Block, ShardProcessor.ProcessedBlocks[seqNo].Block);
        Assert.Empty(ShardProcessor.PendingBlocks);
        BlockSourceMocks[ShardProcessor.ShardId].Verify(x => x.RequestBlockAsync(
            blockData.Id,
            It.IsAny<CancellationToken>()
        ));
    }

    /// <summary>
    /// Process finalized block when one of a necessary block NOT exist in pending blocks collection,
    /// and it was downloaded wrong missing block.
    /// </summary>
    /// <remarks>
    /// Request will be repeated until valid block received.
    /// </remarks>
    [Fact]
    public async Task WrongDownloadedBlock()
    {
        uint seqNo = LastBlock.SeqNo + 1;
        BlockData wrongBlockData = CreateBlockData(
            CreateBlock(seqNo, ShardIdent, new())
        );
        BlockData trueBlockData = CreateBlockData(
            CreateBlock(seqNo, ShardIdent, new() { SeqNo = LastBlock.SeqNo })
        );

        BlockSourceMocks[ShardProcessor.ShardId]
            .SetupSequence(x => x.RequestBlockAsync(
                It.IsAny<TonNodeBlockIdExt>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(new TonNodeDataFull(wrongBlockData))
            .ReturnsAsync(new TonNodeDataFull(trueBlockData));

        await ShardProcessor.ProcessFinalizedBlock(trueBlockData.Id);

        Assert.Equal(trueBlockData.Id, ShardProcessor.LastBlock);
        Assert.Equal(1, ShardProcessor.ProcessedBlocks.Count);
        Assert.Equal(trueBlockData.Block, ShardProcessor.ProcessedBlocks[seqNo].Block);
        Assert.Empty(ShardProcessor.PendingBlocks);
        BlockSourceMocks[ShardProcessor.ShardId].Verify(x => x.RequestBlockAsync(
            trueBlockData.Id,
            It.IsAny<CancellationToken>()
        ), Times.Exactly(2));
    }

    /// <summary>
    /// Process finalized block when one of a necessary block is wrong.
    /// </summary>
    /// <remarks>
    /// Download request will be initiated until valid block received.
    /// </remarks>
    [Fact]
    public async Task WrongPendingBlock()
    {
        uint seqNo = LastBlock.SeqNo + 1;
        IBlockBroadcast blockBroadcast = CreateBroadcast(seqNo, ShardIdent, new());
        BlockData trueBlockData = CreateBlockData(
            CreateBlock(seqNo, ShardIdent, new() { SeqNo = LastBlock.SeqNo })
        );

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);

        BlockSourceMocks[ShardProcessor.ShardId]
            .Setup(x => x.RequestBlockAsync(
                It.IsAny<TonNodeBlockIdExt>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(new TonNodeDataFull(trueBlockData));

        await ShardProcessor.ProcessFinalizedBlock(trueBlockData.Id);

        Assert.Equal(trueBlockData.Id, ShardProcessor.LastBlock);
        Assert.Equal(1, ShardProcessor.ProcessedBlocks.Count);
        Assert.Equal(trueBlockData.Block, ShardProcessor.ProcessedBlocks[seqNo].Block);
        Assert.Empty(ShardProcessor.PendingBlocks);
        BlockSourceMocks[ShardProcessor.ShardId].Verify(x => x.RequestBlockAsync(
            trueBlockData.Id,
            It.IsAny<CancellationToken>()
        ));
    }

    /// <summary>
    /// Try to perform a sequential finalize process.
    /// </summary>
    [Fact]
    public async Task SequentialExecute()
    {
        TonNodeBlockIdExt lastShardBlock = LastBlock;
        int count = 3;

        for (uint i = 1; i <= count; i++)
        {
            IBlockBroadcast blockBroadcast = CreateBroadcast(LastBlockSeqNo + i, ShardIdent, new());
            lastShardBlock = blockBroadcast.Id;

            ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
            await ShardProcessor.ProcessFinalizedBlock(lastShardBlock);

            Assert.Equal(lastShardBlock, ShardProcessor.LastBlock);
        }

        Assert.Equal(lastShardBlock, ShardProcessor.LastBlock);
        Assert.Equal(count, ShardProcessor.ProcessedBlocks.Count);
        Assert.Empty(ShardProcessor.PendingBlocks);
    }

    /// <summary>
    /// Try the case when few master chain blocks has the same shard chain block.
    /// </summary>
    [Fact]
    public async Task MasterchainBlockRepeat()
    {
        IBlockBroadcast blockBroadcast = CreateBroadcast(LastBlockSeqNo + 1, ShardIdent, new());
        TonNodeBlockIdExt lastShardBlock = blockBroadcast.Id;

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
        await ShardProcessor.ProcessFinalizedBlock(lastShardBlock);
        await ShardProcessor.ProcessFinalizedBlock(lastShardBlock);

        Assert.Equal(lastShardBlock, ShardProcessor.LastBlock);
        Assert.Equal(1, ShardProcessor.ProcessedBlocks.Count);
        Assert.Empty(ShardProcessor.PendingBlocks);
    }
    public static IEnumerable<object[]> PendingBlocksData()
    {
        return
        [
            [new[] { LastBlockSeqNo + 1 }],
            [new[] { LastBlockSeqNo + 1, LastBlockSeqNo + 2 }],
            [new[] { LastBlockSeqNo + 1, LastBlockSeqNo + 2, LastBlockSeqNo + 3 }],
            [new[] { LastBlockSeqNo + 3, LastBlockSeqNo + 2, LastBlockSeqNo + 1 }],
            [new[] { LastBlockSeqNo + 3, LastBlockSeqNo + 1, LastBlockSeqNo + 2 }]
        ];
    }
}