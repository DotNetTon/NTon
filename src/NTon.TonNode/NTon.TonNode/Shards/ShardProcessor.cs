using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.Logging;
using NTon.TLB;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode;

public abstract class ShardProcessor : IAsyncDisposable
{
    public ShardId ShardId { get; }
    public TonNodeBlockIdExt LastBlock { get; private set; }

    /// <summary>
    /// The <see cref="BlockInfo.GenUTime"/> value of the <see cref="LastBlock"/> in milliseconds.
    /// </summary>
    public long LastBlockGenTime { get; private set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    public BlocksBuffer ProcessedBlocks => _processedBlocks; // TODO - make it read-only
    public IReadOnlyDictionary<uint, BlockData> PendingBlocks { get; }
    public delegate void BlockProcessed(BlockData blockData);
    public event BlockProcessed OnBlockProcessed = delegate { };
    protected ILoggerFactory? LoggerFactory { get; }
    protected ILogger? Logger { get; }
    protected IBlockchainConfig BlockchainConfig { get; }
    protected IBlockSource BlockSource { get; }
    protected long ExpectedTimeForNextBlock { get; }

    protected readonly CancellationTokenSource _cts = new();
    private readonly BlocksBuffer _processedBlocks;
    protected readonly Dictionary<uint, BlockData> _pendingBlocks = [];
    private readonly TimeSpan _monitoringInterval;
    private readonly PeriodicTimer _monitoringTimer = new(Timeout.InfiniteTimeSpan);
    private Task? _monitoringTask;
    private bool _isDisposed;
    protected ShardProcessor(
        TonNodeBlockIdExt lastBlock,
        IBlockchainConfig blockchainConfig,
        IBlockSourceFactory blockSourceFactory,
        int blocksBufferSize = 100,
        ILoggerFactory? loggerFactory = null
    )
    {
        Workchain workchain = lastBlock.Workchain;

        if (lastBlock.Workchain != workchain)
        {
            throw new ArgumentException(
                $"Must be from '{workchain}'. Actual workchain is '{lastBlock.Workchain}'.",
                nameof(lastBlock)
            );
        }

        SimplexConfigAll simplexConfigAll = blockchainConfig.ConfigSimplex.Value;
        ISimplexConfig? simplexConfig = workchain switch
        {
            Workchain.Masterchain => simplexConfigAll.Masterchain,
            Workchain.Basechain => simplexConfigAll.Shard,
            _ => throw new NotSupportedException($"Workchain '{workchain}' is not supported.")
        };

        if (simplexConfig is null)
            throw new ArgumentException($"Simplex config for '{workchain}' is null.", nameof(simplexConfigAll));

        if (simplexConfig is not SimplexConfigV2 simplexConfigV2)
        {
            throw new ArgumentException(
                $"Simplex config is not type of '{nameof(SimplexConfigV2)}'. " +
                $"Actual is '{simplexConfig.GetType().Name}'.",
                nameof(simplexConfigAll)
            );
        }

        long expectedBlockInterval = simplexConfigV2.NoncriticalParams.TargetRate;
        long toleranceDelay = simplexConfigV2.NoncriticalParams.MaxLeaderWindowDesync;

        ExpectedTimeForNextBlock = expectedBlockInterval + toleranceDelay;
        _monitoringInterval = TimeSpan.FromMilliseconds(expectedBlockInterval);
        _processedBlocks = new(blocksBufferSize);

        ShardId = new(lastBlock);
        LastBlock = lastBlock;
        LoggerFactory = loggerFactory;
        Logger = loggerFactory?.CreateLogger(
            $"{GetType().Name}|{(int)ShardId.Workchain}:{ShardId.Shard.ToHex()}"
        );
        PendingBlocks = _pendingBlocks.AsReadOnly();
        BlockchainConfig = blockchainConfig;
        BlockSource = blockSourceFactory.GetBlockSource(ShardId);
        BlockSource.OnBlockBroadcastReceived += OnBlockBroadcast;
    }
    public virtual void StartMonitoring()
    {
        _monitoringTimer.Period = _monitoringInterval;
        _monitoringTask = MonitoringLoop();
    }

    /// <summary>
    /// Processes a new block broadcast from the network via gossip protocol.
    /// </summary>
    /// <param name="blockBroadcast">The block broadcast.</param>
    protected internal abstract void ProcessBlockBroadcast(IBlockBroadcast blockBroadcast);
    protected abstract void OnNextBlockDownloaded(BlockData blockData);
    protected abstract ValueTask MonitoringAction();

    /// <summary>
    /// Validates block. What will be checked:
    /// <list type="bullet">
    ///     <item><see cref="IBlockIdExt.RootHash">RootHash</see> equality of <paramref name="expectedBlockIdExt"/> and <paramref name="block"/>.</item>
    /// </list>
    /// </summary>
    /// <inheritdoc cref="TLBSchema.GetHash(bool)" path="/exception"/>
    /// <exception cref="BlockValidationException">Will be thrown if block validation fails.</exception>
    protected static void ThrowIfBlockIsInvalid(TonNodeBlockIdExt expectedBlockIdExt, Block block)
    {
        // Isn't necessary to check Workchain, Shard and SeqNo because these values stored in block.
        // If the RootHash is wrong, these values are wrong also.
        if (block.GetHash() != expectedBlockIdExt.RootHash)
        {
            throw new BlockValidationException(
                $"Block '{nameof(IBlockIdExt.RootHash)}' mismatch. " +
                $"Excepted: '{expectedBlockIdExt.RootHash.ToString(BytesEncoding.Base64)}'. " +
                $"Actual: '{block.GetHash().ToString(BytesEncoding.Base64)}'."
            );
        }
    }
    protected bool IsAcceptedAlready(uint seqNo)
    {
        if (!_processedBlocks.ContainsKey(seqNo))
            return false;

        Logger?.Info($"Block {seqNo} processed already.");

        return true;
    }
    protected void AcceptBlock(BlockData blockData)
    {
        _processedBlocks.Add(blockData);
        LastBlock = blockData.Id;
        LastBlockGenTime = (long)blockData.Block.Info.GenUTime * 1000;

#if DEBUG
        Logger?.Debug($"Block #{blockData.Id.SeqNo} processed.");
#endif
    }
    protected void NotifyThatBlockProcessed(BlockData blockData) => OnBlockProcessed(blockData);
    protected async ValueTask<bool> RequestNextBlock(TonNodeBlockIdExt lastKnownBlockId)
    {
        uint seqNo = lastKnownBlockId.SeqNo + 1;

#if DEBUG
        Logger?.Debug($"Requesting next block #{seqNo} from peers.");
#endif

        try
        {
            IDataFullFilled dataFull = await BlockSource.RequestNextBlockAsync(
                lastKnownBlockId,
                _cts.Token
            ).ConfigureAwait(false);

            OnNextBlockDownloaded(new(dataFull));
        }
        catch (OperationCanceledException)
        {
            Logger?.Warn($"Request for next block #{seqNo} timed out.");
        }
        catch (DownloadBlockException e)
        {
#if DEBUG
            Logger?.Debug($"Failed to download next block #{seqNo}. Error: {e.Message}");
#endif

            return false;
        }
        catch (Exception ex)
        {
            Logger?.Error($"Failed to download next block #{seqNo}.", ex);

            return false;
        }

        return true;
    }
    private async Task MonitoringLoop()
    {
        while (await _monitoringTimer.WaitForNextTickAsync().ConfigureAwait(false))
            await MonitoringAction().ConfigureAwait(false);
    }
    private void OnBlockBroadcast(IBlockBroadcast broadcast)
    {
        try
        {
            ProcessBlockBroadcast(broadcast);
        }
        catch (Exception e)
        {
            Logger?.Error(nameof(ProcessBlockBroadcast), e);
        }
    }
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCode().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
    protected virtual async ValueTask DisposeAsyncCode()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        _monitoringTimer.Dispose();

        await _cts.CancelAsync().ConfigureAwait(false);

        if (_monitoringTask is not null)
            await _monitoringTask.ConfigureAwait(false);

        BlockSource.Dispose();
        _cts.Dispose();
    }
}