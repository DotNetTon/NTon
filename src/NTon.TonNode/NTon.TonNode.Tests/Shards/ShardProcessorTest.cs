using Moq;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Shard;
using NTon.TonNode.TL;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.Tests.Shards;

public abstract class ShardProcessorTest<T> : IAsyncDisposable
    where T : ShardProcessor
{
    protected const uint LastBlockSeqNo = 1234567890;
    protected static readonly BlockchainConfig BlockchainConfig = new();
    protected Mock<IBlockSourceFactory> BlockSourceFactoryMock { get; } = new();
    protected Dictionary<ShardId, Mock<IBlockSource>> BlockSourceMocks { get; } = new();
    protected T ShardProcessor { get; }
    protected TonNodeBlockIdExt LastBlock { get; }
    protected ShardIdent ShardIdent { get; }
    public ShardProcessorTest()
    {
        BlockSourceFactoryMock
            .Setup(x => x.GetBlockSource(It.IsAny<ShardId>()))
            .Returns<ShardId>(shardId =>
            {
                if (!BlockSourceMocks.TryGetValue(shardId, out Mock<IBlockSource>? mock))
                    BlockSourceMocks[shardId] = mock = new();

                return mock.Object;
            });

        ShardProcessor = CreateShardProcessor();
        LastBlock = ShardProcessor.LastBlock;
        ShardIdent = new(LastBlock.Shard) { WorkchainId = LastBlock.Workchain };

        Assert.True(ShardProcessor.ProcessedBlocks.IsEmpty);
        Assert.Empty(ShardProcessor.PendingBlocks);
        BlockSourceFactoryMock.Verify(x => x.GetBlockSource(new ShardId(LastBlock)));

        foreach (Mock<IBlockSource> blockSourceMock in BlockSourceMocks.Values)
            blockSourceMock.VerifyAdd(x => x.OnBlockBroadcastReceived += It.IsAny<BlockBroadcastReceived>());
    }
    protected abstract T CreateShardProcessor();
    protected Block CreateBlock(
        uint seqNo,
        ShardIdent shardIdent,
        TonNodeBlockIdExt prevBlock,
        ShardHashes? shardHashes = null
    )
    {
        return new()
        {
            Info = new()
            {
                SeqNo = seqNo,
                Shard = shardIdent,
                PrevRef = new PrevBlockInfo
                {
                    Prev = new()
                    {
                        SeqNo = prevBlock.SeqNo,
                        RootHash = prevBlock.RootHash,
                        FileHash = prevBlock.FileHash
                    }
                },
                GenUTime = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            },
            ValueFlow = new ValueFlowV1(),
            StateUpdate = new()
            {
                Old = new ShardStateUnsplit
                {
                    ShardId = new(),
                    OutMsgQueueInfo = new()
                    {
                        OutQueue = new() { Extra = { 0 } }
                    },
                    ShardAccounts = new() { Extra = { new() } }
                },
                New = new ShardStateUnsplit
                {
                    ShardId = new(),
                    OutMsgQueueInfo = new()
                    {
                        OutQueue = new() { Extra = { 0 } }
                    },
                    ShardAccounts = new() { Extra = { new() } }
                }
            },
            Extra = new()
            {
                InMsgDescriptor = new() { Extra = { new() }},
                OutMsgDescriptor = new() { Extra = { new() }},
                AccountBlocks = new() { Extra = { new() }},
                Custom = new()
                {
                    ShardHashes = shardHashes ?? ShardHashes.Empty,
                    ShardFees = new() { Extra = { new() }}
                }
            }
        };
    }
    protected BlockBroadcast CreateBroadcast(uint seqNo, ShardIdent shardIdent, TonNodeBlockIdExt prevBlock)
        => CreateBroadcast(CreateBlock(seqNo, shardIdent, prevBlock));
    protected BlockBroadcast CreateBroadcast(Block block)
    {
        TonNodeBlockIdExt blockIdExt = block.GetBlockIdExt();

        return new()
        {
            Id = blockIdExt,
            Signatures = [],
            Proof = new(new BlockProof
            {
                ProofFor = new BlockIdExt
                {
                    ShardId = block.Info.Shard,
                    SeqNo = blockIdExt.SeqNo,
                    RootHash = blockIdExt.RootHash,
                    FileHash = blockIdExt.FileHash
                },
                Root = new(block)
            }),
            Data = new(block)
        };
    }
    protected BlockData CreateBlockData(Block block)
    {
        TonNodeBlockIdExt blockIdExt = block.GetBlockIdExt();

        return new BlockData
        {
            Id = blockIdExt,
            Proof = new BlockProof
            {
                ProofFor = new BlockIdExt
                {
                    ShardId = block.Info.Shard,
                    SeqNo = blockIdExt.SeqNo,
                    RootHash = blockIdExt.RootHash,
                    FileHash = blockIdExt.FileHash
                },
                Root = new(block)
            },
            Block = block
        };
    }
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
    protected virtual async ValueTask DisposeAsyncCore()
    {
        BlockSourceFactoryMock.VerifyNoOtherCalls();

        foreach (Mock<IBlockSource> blockSourceMock in BlockSourceMocks.Values)
            blockSourceMock.VerifyNoOtherCalls();

        await ShardProcessor.DisposeAsync().ConfigureAwait(false);
    }
}