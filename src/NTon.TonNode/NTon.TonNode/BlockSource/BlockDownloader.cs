using NTon.Adnl;
using NTon.Adnl.Overlay;
using NTon.Adnl.Overlay.TL;
using NTon.Logging;
using NTon.TL;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode;

public class BlockDownloader : IAsyncDisposable
{
    public TimeSpan ResponseTimeout { get; set; } = TimeSpan.FromMilliseconds(3500);
    public OverlayQuery Query { get; }
    public Task<IDataFullFilled> Completion => _tcs.Task;

    /// <summary>
    /// The number of active tasks polling clients.
    /// </summary>
    public int CountTasks => _activeTasks;

    /// <summary>
    /// The number of clients that are available to poll.
    /// </summary>
    public int QueueSize => _clientsToAks.Count - _clientIndex - 1;

    private readonly ILogger? _logger;
    private readonly IShardOverlay<ITonNodeClient> _overlay;
    private readonly Predicate<IDataFullFilled> _responseValidator;
    private readonly CancellationToken _ct;
    private readonly CancellationTokenRegistration _ctr;
    private readonly TaskCompletionSource<IDataFullFilled> _tcs;
    private readonly List<ITonNodeClient> _clientsToAks;
    private readonly Task[] _askNodeWorkers;
    private int _started;
    private int _activeTasks;
    private int _clientIndex = -1;
    private volatile bool _completed;
    private bool _isDisposed;
    public BlockDownloader(
        IShardOverlay<ITonNodeClient> overlay,
        ITLSchema request,
        Predicate<IDataFullFilled> responseValidator,
        CancellationToken cancellationToken,
        int concurrentTasks = 3,
        ILoggerFactory? loggerFactory = null
    )
    {
        _logger = loggerFactory?.CreateLogger(nameof(BlockDownloader));
        _overlay = overlay;
        _responseValidator = responseValidator;
        _ct = cancellationToken;
        _ctr = cancellationToken.UnsafeRegister(CancellationCallback, this);
        _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _clientsToAks = new(_overlay.Clients.Count);
        _askNodeWorkers = new Task[concurrentTasks];
        Query = new OverlayQuery
        {
            Overlay = overlay.OverlayId.GetHash(),
            Data = request
        }; // ConsensusConfig.max_block_bytes

        for (int i = 0, count = _askNodeWorkers.Length; i < count; i++)
            _askNodeWorkers[i] = Task.CompletedTask;
    }
    public void StartLookup()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (Interlocked.CompareExchange(ref _started, 1, 0) != 0)
            throw new InvalidOperationException("The process of downloading the block started already.");

        _clientsToAks.AddRange(_overlay.Clients.Values);
        _clientsToAks.Sort(TonNodeClientComparer.Instance);

        if (_clientsToAks.Count == 0)
        {
            DownloadBlockException ex = new("Clients list is empty.");

            _tcs.SetException(ex);
            _completed = true;

            throw ex;
        }

        _activeTasks = _askNodeWorkers.Length;

        for (int i = 0, count = _askNodeWorkers.Length; i < count; i++)
            _askNodeWorkers[i] = AskNodeWorker();
    }
    private async Task AskNodeWorker()
    {
        int maxIndex = _clientsToAks.Count;

        while (!_completed)
        {
            int clientIndex = Interlocked.Increment(ref _clientIndex);

            if (clientIndex >= maxIndex)
                break;

            ITonNodeClient client = _clientsToAks[clientIndex];
            _clientsToAks[clientIndex] = null!;

            if (client.IsConnected)
            {
                await AskNextNode(client).ConfigureAwait(false);
            }
#if DEBUG
            else
            {
                _logger?.Trace($"Node {client.PublicKey.GetHash().ToString(BytesEncoding.Base64)} isn't connected.");
            }
#endif
        }

        // If there are last task (_activeTasks == 0) and no clients available for querying,
        // we cannot find the block, so we throw an exception.
        if (Interlocked.Decrement(ref _activeTasks) == 0 && !_completed)
        {
            _completed = true;
            _tcs.TrySetException(new DownloadBlockException("Block not found."));
        }
    }
    private async ValueTask AskNextNode(ITonNodeClient client)
    {
#if DEBUG
        _logger?.Trace($"Ask node {client.PublicKey.GetHash().ToString(BytesEncoding.Base64)}.");
#endif

        try
        {
            using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(_ct);
            cts.CancelAfter(ResponseTimeout);

            DateTime startTime = DateTime.UtcNow;
            IDataFull result = await client.ExecuteQuery<IDataFull>(
                Query,
                cts.Token
            ).ConfigureAwait(false);

            if (result is IDataFullFilled dataFullFilled && _responseValidator(dataFullFilled))
            {
                DateTime endTime = DateTime.UtcNow;

                client.CompletedResponsesCount++;
                client.ResponseLatency = endTime - startTime;

                if (_tcs.TrySetResult(dataFullFilled))
                    _completed = true;
            }
            else
            {
                client.InvalidResponsesCount++;
            }
        }
        catch (OperationCanceledException)
        {
#if DEBUG
            _logger?.Trace($"Request to node {client.PublicKey.GetHash().ToString(BytesEncoding.Base64)} canceled.");
#endif

            if (!_ct.IsCancellationRequested)
                client.CanceledResponsesCount++;
        }
        catch (AdnlException) { }
        catch (Exception e)
        {
            _logger?.Error(
                $"{nameof(AskNextNode)}|{client.PublicKey.GetHash().ToString(BytesEncoding.Base64)}",
                e
            );
        }
    }
    private void Cancel()
    {
        if (_tcs.TrySetCanceled())
            _completed = true;
    }
    private static void CancellationCallback(object? state)
    {
        if (state is not BlockDownloader blockDownloader)
            return;

        blockDownloader.Cancel();
    }
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            await _ctr.DisposeAsync().ConfigureAwait(false);
            Cancel();
            await Task.WhenAll(_askNodeWorkers).ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }
}