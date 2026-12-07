using NTon.Adnl.Overlay;
using NTon.FEC.RaptorQ.Math;
using NTon.Logging;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode;

public class OverlayBlockSource : IBlockSource
{
    public ShardId ShardId { get; }
    public event BlockBroadcastReceived OnBlockBroadcastReceived = delegate { };

    private readonly ILoggerFactory? _loggerFactory;
    private readonly ILogger? _logger;
    private readonly OverlayBlockSourceFactory _blockSourceFactory;
    private bool _isDisposed;
    public OverlayBlockSource(
        ShardId shardId,
        OverlayBlockSourceFactory blockSourceFactory,
        ILoggerFactory? loggerFactory = null
    )
    {
        ShardId = shardId;

        _loggerFactory = loggerFactory;
        _logger = loggerFactory?.CreateLogger(nameof(OverlayBlockSource));
        _blockSourceFactory = blockSourceFactory;

        blockSourceFactory.Overlay.SimpleBroadcasts.OnBroadcastReceived += OnBroadcastReceived;
        blockSourceFactory.Overlay.FecBroadcasts.OnBroadcastReceived += OnBroadcastReceived;
    }
    public Task<IDataFullFilled> RequestNextBlockAsync(
        TonNodeBlockIdExt blockIdExt,
        CancellationToken cancellationToken = default
    )
    {
        uint expectedSeqNo = blockIdExt.SeqNo + 1;
        BlockDownloader blockDownloader = new(
            _blockSourceFactory.Overlay,
            new DownloadNextBlockFull { PrevBlock = blockIdExt },
            x => x.Id.SeqNo == expectedSeqNo,
            cancellationToken,
            loggerFactory: _loggerFactory
        );
        _ = WaitCompletionAndDispose(blockDownloader);

        return blockDownloader.Completion;
    }
    public Task<IDataFullFilled> RequestBlockAsync(
        TonNodeBlockIdExt blockIdExt,
        CancellationToken cancellationToken = default
    )
    {
        BlockDownloader blockDownloader = new(
            _blockSourceFactory.Overlay,
            new DownloadBlockFull { Block = blockIdExt },
            x => x.Id.Equals(blockIdExt),
            cancellationToken,
            loggerFactory: _loggerFactory
        );
        _ = WaitCompletionAndDispose(blockDownloader);

        return blockDownloader.Completion;
    }
    private async Task WaitCompletionAndDispose(BlockDownloader blockDownloader)
    {
        try
        {
            blockDownloader.StartLookup();
            await blockDownloader.Completion.WaitAsync(TimeSpan.FromSeconds(30)).ConfigureAwait(false);
        }
        catch (DownloadBlockException) { }
        catch (Exception e)
        {
            _logger?.Error(nameof(WaitCompletionAndDispose), e);
        }
        finally
        {
            await blockDownloader.DisposeAsync().ConfigureAwait(false);
        }
    }
    private void OnBroadcastReceived(IBroadcastReceiver broadcastReceiver)
    {
        try
        {
            ITonNodeBroadcast broadcast = broadcastReceiver.GetData<ITonNodeBroadcast>();

            switch (broadcast)
            {
                case BlockBroadcast blockBroadcast:
                    ProcessBlockBroadcast(blockBroadcast);
                    break;
                case NewShardBlockBroadcast: break;
                case BlockBroadcastCompressed blockBroadcastCompressed:
                    ProcessBlockBroadcast(blockBroadcastCompressed);
                    break;
                case BlockBroadcastCompressedV2 blockBroadcastCompressedV2:
                    ProcessBlockBroadcast(blockBroadcastCompressedV2);
                    break;
                case NewBlockCandidateBroadcastCompressed: break;
                case ExternalMessageBroadcast: break;
                default:
                    _logger?.Info($"Broadcast data {broadcast.GetType().Name}");
                    break;
            }
        }
        catch (GaussianEliminationException) { }
        catch (TLReaderException e)
        {
            Console.WriteLine(e);
            e.ReaderData.ShowBytes(true);
        }
        catch (Exception e)
        {
            _logger?.Error(nameof(OnBroadcastReceived), e);
        }
    }
    private void ProcessBlockBroadcast(IBlockBroadcast blockBroadcast)
    {
        if (blockBroadcast.Id.Workchain != ShardId.Workchain || blockBroadcast.Id.Shard != ShardId.Shard)
            return;

        OnBlockBroadcastReceived(blockBroadcast);
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _blockSourceFactory.Overlay.SimpleBroadcasts.OnBroadcastReceived -= OnBroadcastReceived;
            _blockSourceFactory.Overlay.FecBroadcasts.OnBroadcastReceived -= OnBroadcastReceived;
            _blockSourceFactory.RemoveBlockSource(ShardId);
        }

        GC.SuppressFinalize(this);
    }
}