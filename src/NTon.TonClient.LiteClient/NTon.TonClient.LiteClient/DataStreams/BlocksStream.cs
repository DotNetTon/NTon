using NTon.Base.TLB;
using NTon.Base.TLB.BinaryTree;
using NTon.Base.TLB.Shard;
using NTon.TonClient.DataStreams;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.DataStreams;

public class BlocksStream(ILiteClient client) : LiteClientDataStream(client), IBlocksStream
{
    public event IBlocksStream.BlockEvent OnBlock = delegate { };

    private Dictionary<long, uint> _shardLastSeqNo1 = [];
    private Dictionary<long, uint> _shardLastSeqNo2 = [];
    private readonly HashSet<BlkId> _blocks = [];
    public override async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await base.StopAsync(cancellationToken).ConfigureAwait(false);

        _shardLastSeqNo1.Clear();
        _shardLastSeqNo2.Clear();
    }
    protected override async Task RequestData(IMasterchainInfo masterchainInfo)
    {
        AllShardsInfo shardsInfo = await Client.GetAllShardsInfo(new GetAllShardsInfo
        {
            Id = masterchainInfo.Last
        }).ConfigureAwait(false);

        _shardLastSeqNo2.Clear();

        foreach (KeyValuePair<Base.TLB.Integers.Int32, Ref<BinTree<ShardDescription>>> row in shardsInfo.Data.Value)
        {
            BinTree<ShardDescription> shardDescriptions = row.Value;

            for (int i = 0; i < shardDescriptions.Count; i++)
            {
                ShardDescription shardDescription = shardDescriptions[i];
                TonNodeBlockIdExt blockId = new()
                {
                    Workchain = (Workchain)row.Key.Value,
                    SeqNo = shardDescription.SeqNo,
                    Shard = shardDescription.NextValidatorShard,
                    FileHash = shardDescription.FileHash,
                    RootHash = shardDescription.RootHash
                };

                _shardLastSeqNo2.Add(blockId.Shard, blockId.SeqNo);

                if (_shardLastSeqNo1.TryGetValue(blockId.Shard, out uint seqNo))
                {
                    if (blockId.SeqNo == seqNo)
                        continue;

                    int gapCount = (int)(blockId.SeqNo - seqNo - 1);

                    if (gapCount > 0)
                    {
                        List<TonNodeBlockIdExt> gapBlocks = new(gapCount);
                        TonNodeBlockIdExt lookupBlock = blockId;

                        while (gapCount > 0)
                        {
                            _blocks.Add(new() { Shard = lookupBlock.Shard, SeqNo = lookupBlock.SeqNo });

                            BlockHeader blockHeader = await Client.GetBlockHeader(new()
                            {
                                Mode = BlockHeaderMode.None,
                                Id = lookupBlock
                            }).ConfigureAwait(false);
                            IReadOnlyList<TonNodeBlockIdExt> parentBlocks = blockHeader.HeaderProof.Data.GetParentBlocks();

                            if (parentBlocks.Count == 1)
                            {
                                lookupBlock = parentBlocks[0];
                                gapBlocks.Add(lookupBlock);
                            }

                            gapCount--;
                        }

                        for (int q = gapBlocks.Count - 1; q >= 0; q--)
                            OnBlock(gapBlocks[q]);
                    }
                }

                OnBlock(blockId);
            }

            (_shardLastSeqNo1, _shardLastSeqNo2) = (_shardLastSeqNo2, _shardLastSeqNo1);
        }
    }
    protected override ValueTask DisposeAsyncCore() => ValueTask.CompletedTask;
    private readonly record struct BlkId
    {
        public long Shard { get; init; }
        public uint SeqNo { get; init; }
    }
}