using NTon.Base.TLB.Blocks;
using NTon.TonNode.TL;

namespace NTon.Tests.TLBSchemas;

public class BlockInfoTest
{
    [Fact]
    public void OneParentBlockCurrentShard()
    {
        BlockInfo blockInfo = new()
        {
            SeqNo = 40485844,
            Shard = new() { ShardPrefixBits = 1, WorkchainId = 0, ShardPrefix = 1UL << 63 },
            PrevRef = new PrevBlockInfo
            {
                Prev = new() { SeqNo = 40485843 }
            }
        };
        TonNodeBlockIdExt prevBlock = new()
        {
            Shard = 0b11L << 62,
            SeqNo = 40485843
        };

        IReadOnlyList<TonNodeBlockIdExt> blocks = blockInfo.GetParentBlocks();

        Assert.Single(blocks);
        Assert.Equal(0b11L << 62, blockInfo.Shard.ShardId);
        Assert.Equal(prevBlock, blocks[0]);
    }

    [Fact]
    public void ParentBlockAfterSplit()
    {
        BlockInfo blockInfo1 = new()
        {
            AfterSplit = true,
            SeqNo = 40485799,
            Shard = new() { ShardPrefixBits = 2, WorkchainId = 0, ShardPrefix = 0 },
            PrevRef = new PrevBlockInfo
            {
                Prev = new() { SeqNo = 40485798 }
            }
        };
        BlockInfo blockInfo2 = new()
        {
            AfterSplit = true,
            SeqNo = 40485799,
            Shard = new() { ShardPrefixBits = 2, WorkchainId = 0, ShardPrefix = 0x40L << 56 },
            PrevRef = new PrevBlockInfo
            {
                Prev = new() { SeqNo = 40485798 }
            }
        };
        TonNodeBlockIdExt prevBlock = new()
        {
            Shard = 0x40L << 56,
            SeqNo = 40485798
        };

        IReadOnlyList<TonNodeBlockIdExt> blocks1 = blockInfo1.GetParentBlocks();
        IReadOnlyList<TonNodeBlockIdExt> blocks2 = blockInfo2.GetParentBlocks();

        Assert.Single(blocks1);
        Assert.Single(blocks2);
        Assert.Equal(0x20L << 56, blockInfo1.Shard.ShardId);
        Assert.Equal(0x60L << 56, blockInfo2.Shard.ShardId);
        Assert.Equal(prevBlock, blocks1[0]);
        Assert.Equal(prevBlock, blocks2[0]);
    }

    [Fact]
    public void ParentBlockAfterMerge()
    {
        BlockInfo blockInfo = new()
        {
            AfterMerge = true,
            SeqNo = 40492217,
            Shard = new() { ShardPrefixBits = 1, WorkchainId = 0, ShardPrefix = 1UL << 63 },
            PrevRef = new PrevBlocksInfo
            {
                Prev1 = new() { SeqNo = 40492030 },
                Prev2 = new() { SeqNo = 40492216 }
            }
        };
        TonNodeBlockIdExt prevBlock1 = new()
        {
            Shard = 0b101L << 61,
            SeqNo = 40492030
        };
        TonNodeBlockIdExt prevBlock2 = new()
        {
            Shard = 0b111L << 61,
            SeqNo = 40492216
        };

        IReadOnlyList<TonNodeBlockIdExt> blocks = blockInfo.GetParentBlocks();

        Assert.Equal(2, blocks.Count);
        Assert.Equal(0b11L << 62, blockInfo.Shard.ShardId);
        Assert.Equal(prevBlock1, blocks[0]);
        Assert.Equal(prevBlock2, blocks[1]);
    }
}