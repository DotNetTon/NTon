using Moq;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Shard;
using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.Shards;

public class ShardingTest : ShardProcessorTest<MasterchainProcessor>
{
    private readonly ShardIdent _shardIdent = new(1L << 63) { WorkchainId = Workchain.Basechain };
    private uint _nextSeqNo = LastBlockSeqNo + 1;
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
    [InlineData(-1)]
    [InlineData(2)]
    public void SkipNonBasechainShardDescription(int workchain)
    {
        ShardIdent shardIdent = new(1L << 63) { WorkchainId = (Workchain)workchain };
        Block block = CreateBlock(_nextSeqNo++, shardIdent, LastBlock, new()
        {
            { workchain, new([new()]) }
        });
        IBlockBroadcast blockBroadcast = CreateBroadcast(block);

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);

        Assert.Equal(blockBroadcast.Id, ShardProcessor.LastBlock);
        Assert.Empty(ShardProcessor.Shards);
    }

    [Fact]
    public async Task BeforeSplit()
    {
        ShardId shardId = new(_shardIdent);
        BlockData shardBlockData = CreateBlockData(
            CreateBlock(_nextSeqNo++, _shardIdent, new())
        );
        ShardDescription shardDescription = new()
        {
            BeforeSplit = true,
            NextValidatorShard = shardBlockData.Id.Shard,
            SeqNo = shardBlockData.Id.SeqNo,
            RootHash = shardBlockData.Id.RootHash,
            FileHash = shardBlockData.Id.FileHash
        };
        Block masterchainBlock = CreateBlock(shardBlockData.Id.SeqNo, ShardIdent, LastBlock, new()
        {
            { (int)shardBlockData.Id.Workchain, new([shardDescription]) }
        });
        IBlockBroadcast blockBroadcast = CreateBroadcast(masterchainBlock);
        TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        BlockSourceMocks[shardId] = new();
        BlockSourceMocks[shardId]
            .Setup(x => x.RequestBlockAsync(
                shardBlockData.Id,
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs.TrySetResult())
            .ReturnsAsync(new TonNodeDataFull(shardBlockData));

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
        await tcs.Task;

        Assert.Equal(blockBroadcast.Id, ShardProcessor.LastBlock);
        Assert.Equal(1, ShardProcessor.ProcessedBlocks.Count);
        Assert.True(ShardProcessor.ProcessedBlocks.TryGetValue(shardBlockData.Id.SeqNo, out BlockData? blockData));
        Assert.Equal(masterchainBlock, blockData.Block);

        ShardchainProcessor processor = Assert.Single(ShardProcessor.Shards).Value;
        Assert.Equal(shardBlockData.Id, processor.LastBlock);

        BlockSourceFactoryMock.Verify(x => x.GetBlockSource(shardId));
        BlockSourceMocks[shardId].Verify(x => x.RequestBlockAsync(
            shardBlockData.Id,
            It.IsAny<CancellationToken>()
        ));
        BlockSourceMocks[shardId].VerifyAdd(
            x => x.OnBlockBroadcastReceived += It.IsAny<BlockBroadcastReceived>()
        );
    }

    [Fact]
    public async Task AfterSplit()
    {
        await BeforeSplit();

        uint seqNo = _nextSeqNo++;
        ShardIdent shard1Ident = new(_shardIdent.GetChildShard(false)) { WorkchainId = _shardIdent.WorkchainId };
        ShardIdent shard2Ident = new(_shardIdent.GetChildShard(true)) { WorkchainId = _shardIdent.WorkchainId };
        ShardId shard0Id = new(_shardIdent);
        ShardId shard1Id = new(shard1Ident);
        ShardId shard2Id = new(shard2Ident);
        BlockData shard1BlockData = CreateBlockData(
            CreateBlock(seqNo, shard1Ident, ShardProcessor.LastBlock)
        );
        BlockData shard2BlockData = CreateBlockData(
            CreateBlock(seqNo, shard2Ident, ShardProcessor.LastBlock)
        );
        ShardDescription shardDescription1 = new()
        {
            NextValidatorShard = shard1BlockData.Id.Shard,
            SeqNo = shard1BlockData.Id.SeqNo,
            RootHash = shard1BlockData.Id.RootHash,
            FileHash = shard1BlockData.Id.FileHash
        };
        ShardDescription shardDescription2 = new()
        {
            NextValidatorShard = shard2BlockData.Id.Shard,
            SeqNo = shard2BlockData.Id.SeqNo,
            RootHash = shard2BlockData.Id.RootHash,
            FileHash = shard2BlockData.Id.FileHash
        };
        Block masterchainBlock = CreateBlock(seqNo, ShardIdent, LastBlock, new()
        {
            { (int)shard1BlockData.Id.Workchain, new([shardDescription1, shardDescription2]) }
        });
        IBlockBroadcast blockBroadcast = CreateBroadcast(masterchainBlock);
        TaskCompletionSource tcs1 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource tcs2 = new(TaskCreationOptions.RunContinuationsAsynchronously);

        BlockSourceMocks[shard1Id] = new();
        BlockSourceMocks[shard1Id]
            .Setup(x => x.RequestBlockAsync(
                shard1BlockData.Id,
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs1.TrySetResult())
            .ReturnsAsync(new TonNodeDataFull(shard1BlockData));
        BlockSourceMocks[shard2Id] = new();
        BlockSourceMocks[shard2Id]
            .Setup(x => x.RequestBlockAsync(
                shard2BlockData.Id,
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs2.TrySetResult())
            .ReturnsAsync(new TonNodeDataFull(shard2BlockData));

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
        await Task.WhenAll(tcs1.Task, tcs2.Task);
        await Task.Delay(20);

        Assert.Equal(blockBroadcast.Id, ShardProcessor.LastBlock);
        Assert.Equal(2, ShardProcessor.ProcessedBlocks.Count);
        Assert.True(ShardProcessor.ProcessedBlocks.TryGetValue(blockBroadcast.Id.SeqNo, out BlockData? blockData));
        Assert.Equal(masterchainBlock, blockData.Block);
        Assert.Equal(2, ShardProcessor.Shards.Count);

        ShardchainProcessor shard1Processor = ShardProcessor.Shards[shard1Ident.ShardId];
        ShardchainProcessor shard2Processor = ShardProcessor.Shards[shard2Ident.ShardId];

        Assert.Equal(shard1BlockData.Id, shard1Processor.LastBlock);
        Assert.Equal(1, shard1Processor.ProcessedBlocks.Count);
        Assert.True(shard1Processor.ProcessedBlocks.TryGetValue(shard1BlockData.Id.SeqNo, out blockData));
        Assert.Equal(shard1BlockData.Block, blockData.Block);
        Assert.Equal(shard2BlockData.Id, shard2Processor.LastBlock);
        Assert.Equal(1, shard2Processor.ProcessedBlocks.Count);
        Assert.True(shard2Processor.ProcessedBlocks.TryGetValue(shard2BlockData.Id.SeqNo, out blockData));
        Assert.Equal(shard2BlockData.Block, blockData.Block);

        BlockSourceFactoryMock.Verify(x => x.GetBlockSource(shard1Id));
        BlockSourceFactoryMock.Verify(x => x.GetBlockSource(shard2Id));
        BlockSourceMocks[shard1Id].VerifyAdd(
            x => x.OnBlockBroadcastReceived += It.IsAny<BlockBroadcastReceived>()
        );
        BlockSourceMocks[shard2Id].VerifyAdd(
            x => x.OnBlockBroadcastReceived += It.IsAny<BlockBroadcastReceived>()
        );
        BlockSourceMocks[shard1Id].Verify(x => x.RequestBlockAsync(
            shard1BlockData.Id,
            It.IsAny<CancellationToken>()
        ));
        BlockSourceMocks[shard2Id].Verify(x => x.RequestBlockAsync(
            shard2BlockData.Id,
            It.IsAny<CancellationToken>()
        ));
        BlockSourceMocks[shard0Id].Verify(x => x.Dispose());
        BlockSourceMocks[shard0Id].VerifyNoOtherCalls();
        BlockSourceMocks.Remove(shard0Id);
    }

    [Fact]
    public async Task BeforeMerge()
    {
        await AfterSplit();

        uint seqNo = _nextSeqNo++;
        ShardIdent shard1Ident = new(_shardIdent.GetChildShard(false)) { WorkchainId = _shardIdent.WorkchainId };
        ShardIdent shard2Ident = new(_shardIdent.GetChildShard(true)) { WorkchainId = _shardIdent.WorkchainId };
        ShardId shard1Id = new(shard1Ident);
        ShardId shard2Id = new(shard2Ident);
        BlockData shard1BlockData = CreateBlockData(
            CreateBlock(seqNo, shard1Ident, ShardProcessor.Shards[shard1Ident.ShardId].LastBlock)
        );
        BlockData shard2BlockData = CreateBlockData(
            CreateBlock(seqNo, shard2Ident, ShardProcessor.Shards[shard2Ident.ShardId].LastBlock)
        );
        ShardDescription shardDescription1 = new()
        {
            WantMerge = true,
            NextValidatorShard = shard1BlockData.Id.Shard,
            SeqNo = shard1BlockData.Id.SeqNo,
            RootHash = shard1BlockData.Id.RootHash,
            FileHash = shard1BlockData.Id.FileHash
        };
        ShardDescription shardDescription2 = new()
        {
            WantMerge = true,
            NextValidatorShard = shard2BlockData.Id.Shard,
            SeqNo = shard2BlockData.Id.SeqNo,
            RootHash = shard2BlockData.Id.RootHash,
            FileHash = shard2BlockData.Id.FileHash
        };
        Block masterchainBlock = CreateBlock(seqNo, ShardIdent, LastBlock, new()
        {
            { (int)shard1BlockData.Id.Workchain, new([shardDescription1, shardDescription2]) }
        });
        IBlockBroadcast blockBroadcast = CreateBroadcast(masterchainBlock);
        TaskCompletionSource tcs1 = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource tcs2 = new(TaskCreationOptions.RunContinuationsAsynchronously);

        BlockSourceMocks[shard1Id]
            .Setup(x => x.RequestBlockAsync(
                shard1BlockData.Id,
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs1.TrySetResult())
            .ReturnsAsync(new TonNodeDataFull(shard1BlockData));
        BlockSourceMocks[shard2Id]
            .Setup(x => x.RequestBlockAsync(
                shard2BlockData.Id,
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs2.TrySetResult())
            .ReturnsAsync(new TonNodeDataFull(shard2BlockData));

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
        await Task.WhenAll(tcs1.Task, tcs2.Task);
        await Task.Delay(20);

        Assert.Equal(blockBroadcast.Id, ShardProcessor.LastBlock);
        Assert.Equal(3, ShardProcessor.ProcessedBlocks.Count);
        Assert.True(ShardProcessor.ProcessedBlocks.TryGetValue(blockBroadcast.Id.SeqNo, out BlockData? blockData));
        Assert.Equal(masterchainBlock, blockData.Block);
        Assert.Equal(2, ShardProcessor.Shards.Count);

        ShardchainProcessor shard1Processor = ShardProcessor.Shards[shard1Ident.ShardId];
        ShardchainProcessor shard2Processor = ShardProcessor.Shards[shard2Ident.ShardId];

        Assert.Equal(shard1BlockData.Id, shard1Processor.LastBlock);
        Assert.Equal(2, shard1Processor.ProcessedBlocks.Count);
        Assert.True(shard1Processor.ProcessedBlocks.TryGetValue(shard1BlockData.Id.SeqNo, out blockData));
        Assert.Equal(shard1BlockData.Block, blockData.Block);
        Assert.Equal(shard2BlockData.Id, shard2Processor.LastBlock);
        Assert.Equal(2, shard2Processor.ProcessedBlocks.Count);
        Assert.True(shard2Processor.ProcessedBlocks.TryGetValue(shard2BlockData.Id.SeqNo, out blockData));
        Assert.Equal(shard2BlockData.Block, blockData.Block);

        BlockSourceMocks[shard1Id].Verify(x => x.RequestBlockAsync(
            shard1BlockData.Id,
            It.IsAny<CancellationToken>()
        ));
        BlockSourceMocks[shard2Id].Verify(x => x.RequestBlockAsync(
            shard2BlockData.Id,
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task AfterMerge()
    {
        await BeforeMerge();

        ShardIdent shard1Ident = new(_shardIdent.GetChildShard(false)) { WorkchainId = _shardIdent.WorkchainId };
        ShardIdent shard2Ident = new(_shardIdent.GetChildShard(true)) { WorkchainId = _shardIdent.WorkchainId };
        ShardId shard0Id = new(_shardIdent);
        ShardId shard1Id = new(shard1Ident);
        ShardId shard2Id = new(shard2Ident);
        BlockData shardBlockData = CreateBlockData(
            CreateBlock(_nextSeqNo++, _shardIdent, new()) // need pass two block
        );
        ShardDescription shardDescription = new()
        {
            NextValidatorShard = shardBlockData.Id.Shard,
            SeqNo = shardBlockData.Id.SeqNo,
            RootHash = shardBlockData.Id.RootHash,
            FileHash = shardBlockData.Id.FileHash
        };
        Block masterchainBlock = CreateBlock(shardBlockData.Id.SeqNo, ShardIdent, LastBlock, new()
        {
            { (int)shardBlockData.Id.Workchain, new([shardDescription]) }
        });
        IBlockBroadcast blockBroadcast = CreateBroadcast(masterchainBlock);
        TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        BlockSourceMocks[shard0Id] = new();
        BlockSourceMocks[shard0Id]
            .Setup(x => x.RequestBlockAsync(
                shardBlockData.Id,
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs.TrySetResult())
            .ReturnsAsync(new TonNodeDataFull(shardBlockData));

        ShardProcessor.ProcessBlockBroadcast(blockBroadcast);
        await tcs.Task;
        await Task.Delay(20);

        Assert.Equal(blockBroadcast.Id, ShardProcessor.LastBlock);
        Assert.Equal(4, ShardProcessor.ProcessedBlocks.Count);
        Assert.True(ShardProcessor.ProcessedBlocks.TryGetValue(blockBroadcast.Id.SeqNo, out BlockData? blockData));
        Assert.Equal(masterchainBlock, blockData.Block);

        ShardchainProcessor processor = Assert.Single(ShardProcessor.Shards).Value;
        Assert.Equal(shardBlockData.Id, processor.LastBlock);
        Assert.Equal(1, processor.ProcessedBlocks.Count);
        Assert.True(processor.ProcessedBlocks.TryGetValue(shardBlockData.Id.SeqNo, out blockData));
        Assert.Equal(shardBlockData.Block, blockData.Block);

        BlockSourceFactoryMock.Verify(x => x.GetBlockSource(shard0Id));
        BlockSourceMocks[shard0Id].VerifyAdd(
            x => x.OnBlockBroadcastReceived += It.IsAny<BlockBroadcastReceived>()
        );
        BlockSourceMocks[shard0Id].Verify(x => x.RequestBlockAsync(
            shardBlockData.Id,
            It.IsAny<CancellationToken>()
        ));
        BlockSourceMocks[shard1Id].Verify(x => x.Dispose());
        BlockSourceMocks[shard2Id].Verify(x => x.Dispose());
    }
}