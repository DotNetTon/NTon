namespace NTon.TonNode.Tests;

/*public class ValidateBlockBroadcastTest
{
    private readonly TonFullNode _node;
    private readonly Mock<IBlockBroadcast> _broadcast = new();
    public ValidateBlockBroadcastTest()
    {
        Block keyBlock = new()
        {
            Info = new BlockInfo()
            {
                SeqNo = 57124598,
                PrevRef = null!,
                Shard = null!
            },
            ValueFlow = null!,
            StateUpdate = null!,
            Extra = new()
            {
                Custom = new()
                {
                    ShardHashes = [],
                    ShardFees = [],
                    ConfigParams = new()
                    {
                        ConfigAddress = new ConfigAddress(Hash.Zero),
                        Config = new()
                        {
                            ConfigCatchain = new()
                            {
                                Value = new CatchainConfigV2()
                                {
                                    ShuffleMcValidators = true
                                }
                            },
                            CurrentValidators = new CurrentValidators()
                            {
                                Value = new ValidatorSetV2()
                                {

                                }
                            }
                        }
                    }
                }
            }
        };
        Block broadcastBlock = new()
        {
            Extra = new(),
            StateUpdate = new()
            {
                New = new ShardStateUnsplit()
                {
                    ShardId = new(),
                    OutMsgQueueInfo = new()
                    {
                        OutQueue = [],
                        ProcInfo = []
                    }
                },
                Old = new ShardStateUnsplit()
                {
                    ShardId = new(),
                    OutMsgQueueInfo = new()
                    {
                        OutQueue = [],
                        ProcInfo = []
                    }
                }
            },
            Info = new()
            {
                SeqNo = 57124894,
                PrevKeyBlockSeqNo = 57124598,
                PrevRef = new PrevBlockInfo() { Prev = new() },
                Shard = new()
            },
            ValueFlow = new ValueFlowV2()
        };
        ShardStateUnsplit shardState = new()
        {
            SeqNo = keyBlock.Info.SeqNo,
            OutMsgQueueInfo = null!,
            ShardId = null!
        };
        BlockProof blockProof = new()
        {
            ProofFor = new()
            {
                ShardId = new() { WorkchainId = -1 },
                SeqNo = broadcastBlock.Info.SeqNo
            },
            Root = new(broadcastBlock)
        };
        TonNodeBlockIdExt blockId = new()
        {
            SeqNo = broadcastBlock.Info.SeqNo,
            Workchain = -1,
            FileHash = Hash.FromHex("51D9DF1FBF7D38621B6C4876D6A1DA7532375113073C10ED317272652C52191D")
        };
        SignatureSetOrdinary signatureSet = new()
        {
            CatchainSeqNo = 785803,
            ValidatorSetHash = 2973497651,
            Signatures = []
        };

        _node = new(keyBlock, shardState);
        _broadcast.SetupGet(x => x.Id).Returns(blockId);
        _broadcast.SetupGet(x => x.Signatures).Returns(signatureSet);
        _broadcast.SetupGet(x => x.Proof).Returns(blockProof);
        _broadcast.SetupGet(x => x.Data).Returns(broadcastBlock);
    }

    [Fact]
    public void Test()
    {
        _node.ValidateBlockBroadcast(_broadcast.Object);
    }
}*/