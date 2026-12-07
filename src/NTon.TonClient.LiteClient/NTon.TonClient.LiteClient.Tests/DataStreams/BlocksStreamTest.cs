using Moq;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Shard;
using NTon.Proofs;
using NTon.TonClient.LiteClient.DataStreams;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.Tests.DataStreams;

public class BlocksStreamTest : BaseStreamTest
{
    private readonly BlocksStream _stream;
    private readonly List<IBlockIdExt> _newBlocks = [];
    private readonly List<Exception> _errors = [];
    private readonly Workchain _workchain = Workchain.Masterchain;
    public BlocksStreamTest()
    {
        _stream = new(_liteClient.Object);
        _stream.OnBlock += _newBlocks.Add;
        _stream.OnError += _errors.Add;
    }

    [Fact]
    public async Task FirstBlocks()
    {
        ShardDescription shardDescr1 = new()
        {
            NextValidatorShard = 1,
            SeqNo = 1,
            RootHash = Hash.FromHex(new string('1', 64)),
            FileHash = Hash.FromHex(new string('2', 64)),
        };
        ShardDescription shardDescr2 = new()
        {
            NextValidatorShard = 2,
            SeqNo = 2,
            RootHash = Hash.FromHex(new string('3', 64)),
            FileHash = Hash.FromHex(new string('4', 64)),
        };

        SetupGetAllShardsInfo([[
            shardDescr1,
            shardDescr2
        ]]);
        Task tcs = SetupMasterchainInfo([1]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(2);
        VerifyGetAllShardsInfo(1);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Equal(2, _newBlocks.Count);
        AssertBlock(_newBlocks[0], shardDescr1);
        AssertBlock(_newBlocks[1], shardDescr2);
    }

    [Fact]
    public async Task RepeatBlock()
    {
        ShardDescription shardDescr1 = new()
        {
            NextValidatorShard = 1,
            SeqNo = 1,
            RootHash = Hash.FromHex(new string('1', 64)),
            FileHash = Hash.FromHex(new string('2', 64))
        };
        ShardDescription shardDescr2 = new()
        {
            NextValidatorShard = 2,
            SeqNo = 2,
            RootHash = Hash.FromHex(new string('3', 64)),
            FileHash = Hash.FromHex(new string('4', 64))
        };
        ShardDescription shardDescr3 = new()
        {
            NextValidatorShard = shardDescr1.NextValidatorShard,
            SeqNo = 2,
            RootHash = Hash.FromHex(new string('5', 64)),
            FileHash = Hash.FromHex(new string('6', 64))
        };

        SetupGetAllShardsInfo([
            [shardDescr2, shardDescr1],
            [shardDescr2, shardDescr3],
        ]);
        Task tcs = SetupMasterchainInfo([1, 2]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(3);
        VerifyGetAllShardsInfo(2);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Equal(3, _newBlocks.Count);
        AssertBlock(_newBlocks[0], shardDescr2);
        AssertBlock(_newBlocks[1], shardDescr1);
        AssertBlock(_newBlocks[2], shardDescr3);
    }

    [Fact]
    public async Task GapBlocks()
    {
        ShardDescription shardDescr1 = new() { NextValidatorShard = 0x2000000000000000, SeqNo = 47871583 };
        ShardDescription shardDescr2 = new() { NextValidatorShard = 0x6000000000000000, SeqNo = 47891700 };
        ShardDescription shardDescr3 = new() // gap
        {
            NextValidatorShard = shardDescr1.NextValidatorShard,
            SeqNo = 47871584,
            RootHash = Hash.FromHex(new string('1', 64)),
            FileHash = Hash.FromHex(new string('2', 64))
        };
        ShardDescription shardDescr4 = new() // gap
        {
            NextValidatorShard = shardDescr1.NextValidatorShard,
            SeqNo = 47871585,
            RootHash = Hash.FromHex(new string('3', 64)),
            FileHash = Hash.FromHex(new string('4', 64))
        };
        ShardDescription shardDescr5 = new()
        {
            NextValidatorShard = shardDescr1.NextValidatorShard,
            SeqNo = 47871586,
            RootHash = Hash.FromHex(new string('5', 64)),
            FileHash = Hash.FromHex(new string('6', 64))
        };
        ShardDescription shardDescr6 = new() { NextValidatorShard = shardDescr2.NextValidatorShard, SeqNo = 47891701 };

        SetupGetBlockHeader([
            (
                new ShardIdent { ShardPrefixBits = 2, WorkchainId = _workchain },
                new PrevBlockInfo { Prev = GetExtBlockRef(shardDescr4) }
            ),
            (
                new ShardIdent { ShardPrefixBits = 2, WorkchainId = _workchain },
                new PrevBlockInfo { Prev = GetExtBlockRef(shardDescr3) }
            )
        ]);
        SetupGetAllShardsInfo([
            [shardDescr1, shardDescr2],
            [shardDescr5, shardDescr6],
        ]);
        Task tcs = SetupMasterchainInfo([42806154, 42806155]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(3);
        VerifyGetAllShardsInfo(2);
        VerifyGetBlockHeader(shardDescr5);
        VerifyGetBlockHeader(shardDescr4);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Equal(6, _newBlocks.Count);
        AssertBlock(_newBlocks[0], shardDescr1);
        AssertBlock(_newBlocks[1], shardDescr2);
        AssertBlock(_newBlocks[2], shardDescr3);
        AssertBlock(_newBlocks[3], shardDescr4);
        AssertBlock(_newBlocks[4], shardDescr5);
        AssertBlock(_newBlocks[5], shardDescr6);
    }

    [Fact]
    public async Task SplitMergeBlocks()
    {
        ShardDescription shardDescr1 = new()
        {
            NextValidatorShard = 0x4000000000000000,
            SeqNo = 40485798,
            RootHash = Hash.FromHex(new string('1', 64)),
            FileHash = Hash.FromHex(new string('2', 64)),
        };

        // split
        ShardDescription shardDescr2 = new()
        {
            NextValidatorShard = 0x2000000000000000,
            SeqNo = shardDescr1.SeqNo + 1,
            RootHash = Hash.FromHex(new string('1', 64)),
            FileHash = Hash.FromHex(new string('2', 64)),
        };
        ShardDescription shardDescr3 = new()
        {
            NextValidatorShard = 0x6000000000000000,
            SeqNo = shardDescr1.SeqNo + 1,
            RootHash = Hash.FromHex(new string('3', 64)),
            FileHash = Hash.FromHex(new string('4', 64)),
        };

        // merge
        ShardDescription shardDescr4 = new()
        {
            NextValidatorShard = shardDescr1.NextValidatorShard,
            SeqNo = shardDescr1.SeqNo + 2,
            RootHash = Hash.FromHex(new string('5', 64)),
            FileHash = Hash.FromHex(new string('6', 64)),
        };

        SetupGetAllShardsInfo([
            [shardDescr1],
            [shardDescr2, shardDescr3],
            [shardDescr4]
        ]);
        Task tcs = SetupMasterchainInfo([34607821, 34607822, 34607823]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(4);
        VerifyGetAllShardsInfo(3);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Equal(4, _newBlocks.Count);
        AssertBlock(_newBlocks[0], shardDescr1);
        AssertBlock(_newBlocks[1], shardDescr2);
        AssertBlock(_newBlocks[2], shardDescr3);
        AssertBlock(_newBlocks[3], shardDescr4);
    }
    private void SetupGetAllShardsInfo(IEnumerable<IEnumerable<ShardDescription>> responses)
    {
        var setup = _liteClient.SetupSequence(x => x.GetAllShardsInfo(
            It.IsAny<GetAllShardsInfo>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>()
        ));

        foreach (IEnumerable<ShardDescription> descriptions in responses)
        {
            ShardHashes shardHashes = new()
            {
                { (int)_workchain, new([.. descriptions]) }
            };

            setup = setup.ReturnsAsync(new AllShardsInfo { Data = new(shardHashes), Id = null!, Proof = null! });
        }
    }
    private void SetupGetBlockHeader(IEnumerable<(ShardIdent, IBlockPrevInfo)> responses)
    {
        var setup = _liteClient.SetupSequence(x => x.GetBlockHeader(
            It.IsAny<GetBlockHeader>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>())
        );

        foreach ((ShardIdent, IBlockPrevInfo) row in responses)
        {
            setup = setup.ReturnsAsync(new BlockHeader
            {
                Id = null!,
                Mode = BlockHeaderMode.None,
                HeaderProof = new MerkleBlockProof(new Block
                {
                    GlobalId = NetworkType.Main,
                    Extra = new()
                    {
                        RandSeed = Hash.Zero,
                        CreatedBy = Hash.Zero
                    },
                    StateUpdate = new()
                    {
                        New = null!,
                        Old = null!
                    },
                    ValueFlow = new ValueFlowV1(),
                    Info = new()
                    {
                        Shard = row.Item1,
                        PrevRef = row.Item2
                    }
                })
            });
        }
    }
    private void VerifyGetAllShardsInfo(int count)
    {
        _liteClient.Verify(x => x.GetAllShardsInfo(
            It.IsAny<GetAllShardsInfo>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>()
        ), Times.Exactly(count));
    }
    private void VerifyGetBlockHeader(ShardDescription shardDescr)
    {
        _liteClient.Verify(x => x.GetBlockHeader(new()
        {
            Mode = BlockHeaderMode.None,
            Id = new()
            {
                Workchain = _workchain,
                Shard = shardDescr.NextValidatorShard,
                SeqNo = shardDescr.SeqNo,
                RootHash = shardDescr.RootHash,
                FileHash = shardDescr.FileHash
            }
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()));
    }
    private void AssertBlock(IBlockIdExt blockId, ShardDescription shardDescr)
    {
        Assert.Equal(_workchain, blockId.Workchain);
        Assert.Equal(shardDescr.NextValidatorShard, blockId.Shard);
        Assert.Equal(shardDescr.SeqNo, blockId.SeqNo);
        Assert.Equal(shardDescr.RootHash, blockId.RootHash);
        Assert.Equal(shardDescr.FileHash, blockId.FileHash);
    }
    private static ExtBlockRef GetExtBlockRef(ShardDescription shardDescr)
    {
        return new()
        {
            SeqNo = shardDescr.SeqNo,
            RootHash = shardDescr.RootHash,
            FileHash = shardDescr.FileHash
        };
    }
}