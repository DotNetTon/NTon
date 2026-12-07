using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Shard;
using NTon.Logging;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode;

public class ShardchainProcessor : ShardProcessor
{
    private readonly Lock _syncRoot = new();
    private readonly List<BlockData> _pendingBlocksBuffer = new(4);
    private readonly Channel<TonNodeBlockIdExt> _finalizeChannel;
    private readonly Task _finalizeWorkerTask;
    private bool _isDisposed;
    private bool _isCompleted;
    public ShardchainProcessor(
        TonNodeBlockIdExt lastBlock,
        IBlockchainConfig blockchainConfig,
        IBlockSourceFactory blockSourceFactory,
        int blocksBufferSize = 100,
        ILoggerFactory? loggerFactory = null
    ) : base(lastBlock, blockchainConfig, blockSourceFactory, blocksBufferSize, loggerFactory)
    {
        _finalizeChannel = Channel.CreateUnbounded<TonNodeBlockIdExt>(new()
        {
            SingleReader = true,
            SingleWriter = true
        });
        _finalizeWorkerTask = FinalizeWorker();
    }
    protected internal override void ProcessBlockBroadcast(IBlockBroadcast blockBroadcast)
    {
        uint seqNo = blockBroadcast.Id.SeqNo;

#if DEBUG
        Logger?.Debug($"Block broadcast with seqno '{seqNo}' received.");
#endif

        lock (_syncRoot)
        {
            if (seqNo <= LastBlock.SeqNo)
            {
                Logger?.Warn($"Received old block #{seqNo}, current is #{LastBlock.SeqNo}");

                return;
            }

            if (!_pendingBlocks.TryGetValue(seqNo, out BlockData? pendingBlock))
            {
                _pendingBlocks.Add(seqNo, new(blockBroadcast));
            }
            else if (pendingBlock.Id.Equals(blockBroadcast.Id))
            {
#if DEBUG
                Logger?.Debug($"Block broadcast with seqno '{seqNo}' has different BlockIdExt.");
#endif
            }
        }
    }

    /// <inheritdoc cref="ProcessFinalizedBlock"/>
    internal void EnqueueFinalizedBlock(TonNodeBlockIdExt shardBlock)
        => _finalizeChannel.Writer.TryWrite(shardBlock);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="shardBlock">
    /// The finalized shardchain block ID. It's a block ID that constructed from
    /// <see cref="ShardDescription"/> and stored in <see cref="ShardHashes"/> of a masterchain block.
    /// </param>
    internal async Task ProcessFinalizedBlock(TonNodeBlockIdExt shardBlock)
    {
        uint lastSeqNo;

        lock (_syncRoot)
        {
            lastSeqNo = LastBlock.SeqNo;

            if (shardBlock.SeqNo < lastSeqNo)
                return;

            // if shard is "after split", need to process LastBlock (current)
            if (shardBlock.SeqNo == lastSeqNo && ProcessedBlocks.Count == 0)
                lastSeqNo--;
        }

        try
        {
            while (shardBlock.SeqNo > lastSeqNo)
            {
                BlockData blockData = await GetPendingBlock(shardBlock).ConfigureAwait(false);

                _pendingBlocksBuffer.Add(blockData);

                if (shardBlock.SeqNo - 1 <= lastSeqNo)
                    break;

                // If PrevRef contains 2 blocks, it means that block is the start of this shardchain (AfterMerge),
                // and do not need to download older blocks
                if (blockData.Block.Info.PrevRef is not PrevBlockInfo prevBlockInfo)
                    break;

                shardBlock = shardBlock with
                {
                    SeqNo = prevBlockInfo.Prev.SeqNo,
                    RootHash = prevBlockInfo.Prev.RootHash,
                    FileHash = prevBlockInfo.Prev.FileHash
                };
            }

            lock (_syncRoot)
            {
                for (int i = _pendingBlocksBuffer.Count - 1; i >= 0; i--)
                {
                    BlockData blockData = _pendingBlocksBuffer[i];

                    if (IsAcceptedAlready(blockData.Id.SeqNo))
                        continue;

                    AcceptBlock(blockData);
                    NotifyThatBlockProcessed(blockData);
                }
            }
        }
        finally
        {
            _pendingBlocksBuffer.Clear();
        }
    }
    protected override void OnNextBlockDownloaded(BlockData blockData) { }
    protected override ValueTask MonitoringAction() => ValueTask.CompletedTask;
    private async Task FinalizeWorker()
    {
        ChannelReader<TonNodeBlockIdExt> reader = _finalizeChannel.Reader;

        while (!_isDisposed)
        {
            if (!await reader.WaitToReadAsync().ConfigureAwait(false))
                continue;

            while (reader.TryRead(out TonNodeBlockIdExt? shardBlock))
            {
                try
                {
                    await ProcessFinalizedBlock(shardBlock).ConfigureAwait(false);
                }
                catch (Exception e)
                {
                    Logger?.Error(nameof(FinalizeWorker), e);
                }
            }
        }
    }
    private bool TryGetValidPendingBroadcast(
        TonNodeBlockIdExt blockIdExt,
        [NotNullWhen(true)] out BlockData? blockData
    )
    {
        lock (_syncRoot)
        {
            if (!_pendingBlocks.Remove(blockIdExt.SeqNo, out blockData))
                return false;
        }

        if (!blockIdExt.Equals(blockData.Id))
            return false;

        try
        {
            ThrowIfBlockIsInvalid(blockIdExt, blockData.Block);

            return true;
        }
        catch (Exception e)
        {
#if DEBUG
            Logger?.Debug($"Block broadcast with seqno '{blockIdExt.SeqNo}' is invalid. Reason: {e.Message}");
#endif
        }

        return false;
    }
    private async ValueTask<BlockData> GetPendingBlock(TonNodeBlockIdExt blockIdExt)
    {
        uint seqNo = blockIdExt.SeqNo;

        while (!_isCompleted)
        {
            if (TryGetValidPendingBroadcast(blockIdExt, out BlockData? pendingBlock))
                return pendingBlock;

#if DEBUG
            Logger?.Debug($"Requesting block #{seqNo} from peers.");
#endif

            try
            {
                IDataFullFilled dataFull = await BlockSource.RequestBlockAsync(
                    blockIdExt,
                    _cts.Token
                ).ConfigureAwait(false);
                BlockData blockData = new(dataFull);

                ThrowIfBlockIsInvalid(blockIdExt, blockData.Block);

                return blockData;
            }
            catch (OperationCanceledException)
            {
                Logger?.Warn(
                    $"Request for block '" +
                    $"{(int)blockIdExt.Workchain}," +
                    $"{blockIdExt.Shard.ToHex()}," +
                    $"{blockIdExt.SeqNo}," +
                    $"{blockIdExt.RootHash}," +
                    $"{blockIdExt.FileHash}" +
                    $"' timed out."
                );
            }
            catch (DownloadBlockException e)
            {
                Logger?.Warn(
                    $"Failed to download block '" +
                    $"{(int)blockIdExt.Workchain}," +
                    $"{blockIdExt.Shard.ToHex()}," +
                    $"{blockIdExt.SeqNo}," +
                    $"{blockIdExt.RootHash}," +
                    $"{blockIdExt.FileHash}" +
                    $"'. Error: {e.Message}"
                );

                await Task.Delay(2000).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger?.Error(
                    $"Failed to download block '" +
                    $"{(int)blockIdExt.Workchain}," +
                    $"{blockIdExt.Shard.ToHex()}," +
                    $"{blockIdExt.SeqNo}," +
                    $"{blockIdExt.RootHash}," +
                    $"{blockIdExt.FileHash}" +
                    $"'.",
                    ex
                );

                if (ex is not BlockValidationException)
                    await Task.Delay(2000).ConfigureAwait(false);
            }
        }

        throw new ObjectDisposedException(GetType().Name);
    }
    protected override async ValueTask DisposeAsyncCode()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _finalizeChannel.Writer.TryComplete();

            await _finalizeWorkerTask.ConfigureAwait(false);
            await base.DisposeAsyncCode().ConfigureAwait(false);

            _isCompleted = true;
        }
    }
}