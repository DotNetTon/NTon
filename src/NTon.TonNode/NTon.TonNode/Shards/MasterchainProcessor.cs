using System.Collections.Frozen;
using NTon.Base.TLB;
using NTon.Base.TLB.BinaryTree;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Shard;
using NTon.Logging;
using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;
using Int32 = NTon.Base.TLB.Integers.Int32;

namespace NTon.TonNode;

public class MasterchainProcessor : ShardProcessor
{
    public IReadOnlyDictionary<long, ShardchainProcessor> Shards { get; private set; }
        = FrozenDictionary<long, ShardchainProcessor>.Empty;
    public delegate void ShardCreated(ShardchainProcessor processor);
    public delegate void ShardRemoved(ShardchainProcessor processor);
    public event ShardCreated OnShardCreated = delegate { };
    public event ShardRemoved OnShardRemoved = delegate { };

    private readonly Lock _syncRoot = new();
    private readonly Dictionary<long, ShardchainProcessor> _shards = [];
    private readonly IBlockSourceFactory _blockSourceFactory;
    private readonly ISignatureSetValidator _signatureSetValidator;
    private readonly ShardProcessorDisposer _shardProcessorDisposer;
    private bool _isDisposed;
    public MasterchainProcessor(
        TonNodeBlockIdExt lastBlock,
        IBlockchainConfig blockchainConfig,
        IBlockSourceFactory blockSourceFactory,
        ISignatureSetValidator? signatureSetValidator = null,
        int blocksBufferSize = 100,
        ILoggerFactory? loggerFactory = null
    ) : base(lastBlock, blockchainConfig, blockSourceFactory, blocksBufferSize, loggerFactory)
    {
        _blockSourceFactory = blockSourceFactory;
        _signatureSetValidator = signatureSetValidator ?? new SignatureSetValidator(blockchainConfig, ShardId);
        _shardProcessorDisposer = new(Logger);
    }

    /// <inheritdoc/>
    /// <inheritdoc cref="ProcessBlock"/>
    protected internal override void ProcessBlockBroadcast(IBlockBroadcast blockBroadcast)
    {
        uint seqNo = blockBroadcast.Id.SeqNo;

#if DEBUG
        Logger?.Debug($"Block broadcast with seqno '{seqNo}' received.");
#endif

        lock (_syncRoot)
        {
            uint lastKnownBlockSeqNo = LastBlock.SeqNo;

            if (seqNo <= lastKnownBlockSeqNo)
            {
                Logger?.Warn($"Received old block #{seqNo}, current is #{lastKnownBlockSeqNo}");

                return;
            }

            if (seqNo > lastKnownBlockSeqNo + 1)
            {
                // If the block is newer than the last known block,
                // put it in the pending blocks collection to process it later;
                _pendingBlocks.TryAdd(seqNo, new(blockBroadcast));
            }
            else
            {
                // otherwise, process this block
                ProcessBlock(new(blockBroadcast));
            }
        }
    }
    protected override void OnNextBlockDownloaded(BlockData blockData)
    {
        if (blockData.Signatures is null)
            throw new DownloadBlockException($"Block with seqno '{blockData.Id.SeqNo}' has no signatures.");

        ProcessBlock(blockData);
    }
    protected override async ValueTask MonitoringAction()
    {
        while (!_isDisposed)
        {
            TonNodeBlockIdExt lastKnownBlockId;
            long timeSinceLastBlock;

            lock (_syncRoot)
            {
                lastKnownBlockId = LastBlock;

                if (_pendingBlocks.Remove(lastKnownBlockId.SeqNo + 1, out BlockData? pendingBlock))
                {
                    ProcessBlock(pendingBlock);

                    continue;
                }

                timeSinceLastBlock = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - LastBlockGenTime;
            }

            if (timeSinceLastBlock <= ExpectedTimeForNextBlock)
                break;

            if (!await RequestNextBlock(lastKnownBlockId).ConfigureAwait(false))
                break;
        }
    }

    /// <inheritdoc cref="ShardProcessor.ThrowIfBlockIsInvalid(TonNodeBlockIdExt, Block)" path="/exception"/>
    /// <inheritdoc cref="ISignatureSetValidator.VerifySignatures" path="/exception"/>
    private void ProcessBlock(BlockData blockData)
    {
        lock (_syncRoot)
        {
            if (IsAcceptedAlready(blockData.Id.SeqNo))
                return;

            ThrowIfBlockIsInvalid(blockData.Id, blockData.Block);
            _signatureSetValidator.VerifySignatures(blockData.Signatures!, blockData.Id);
            AcceptBlock(blockData);
            FinalizeShardBlocks(blockData.Block.Extra.Custom!.ShardHashes);
            NotifyThatBlockProcessed(blockData);
        }
    }
    private void FinalizeShardBlocks(ShardHashes shardHashes)
    {
        foreach (KeyValuePair<Int32, Ref<BinTree<ShardDescription>>> workchainShards in shardHashes)
        {
            Workchain workchain = (Workchain)workchainShards.Key.Value;
            BinTree<ShardDescription> shards = workchainShards.Value.Value;

            if (workchain != Workchain.Basechain)
            {
                Logger?.Warn($"Shard hashes collection contains workchain with ID '{workchainShards.Key.Value}'.");

                continue;
            }

            foreach (ShardDescription shardDescription in shards)
            {
                TonNodeBlockIdExt lastKnownShardBlock = shardDescription.GetBlockIdExt(workchain);

                if (!Shards.TryGetValue(lastKnownShardBlock.Shard, out ShardchainProcessor? shardProcessor))
                {
                    shardProcessor = new(
                        lastKnownShardBlock,
                        BlockchainConfig,
                        _blockSourceFactory,
                        ProcessedBlocks.Capacity,
                        LoggerFactory
                    );
                    _shards.Add(lastKnownShardBlock.Shard, shardProcessor);
                    OnShardCreated(shardProcessor);
                }

                shardProcessor.EnqueueFinalizedBlock(lastKnownShardBlock);
            }

            if (Shards.Count != _shards.Count)
                Shards = _shards.ToFrozenDictionary();

            if (Shards.Count == shards.Count)
                continue;

            foreach (long shardId in Shards.Keys)
            {
                if (shards.All(x => x.NextValidatorShard != shardId))
                {
                    if (_shards.Remove(shardId, out ShardchainProcessor? shardProcessor))
                    {
                        _shardProcessorDisposer.DisposeProcessor(shardProcessor);
                        OnShardRemoved(shardProcessor);
                    }
                }
            }

            if (Shards.Count != _shards.Count)
                Shards = _shards.ToFrozenDictionary();
        }
    }
    protected override async ValueTask DisposeAsyncCode()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            await base.DisposeAsyncCode().ConfigureAwait(false);

            foreach (ShardchainProcessor blockProcessor in Shards.Values)
                await blockProcessor.DisposeAsync().ConfigureAwait(false);
        }
    }
}