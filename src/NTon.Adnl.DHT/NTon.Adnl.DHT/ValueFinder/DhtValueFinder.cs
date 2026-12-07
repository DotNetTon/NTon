using System.Threading.Channels;
using NTon.Adnl.DHT.TL;
using NTon.Crypto.Ed25519;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.DHT;

internal class DhtValueFinder : IAsyncDisposable
{
    public TimeSpan ResponseTimeout { get; set; } = TimeSpan.FromMilliseconds(2500);
    public DhtFindValue Request { get; }
    public Task<DhtValue> Completion => _tcs.Task;

    /// <summary>
    /// The number of active tasks polling clients.
    /// </summary>
    public int CountTasks => _activeTasks;

    /// <summary>
    /// The number of clients that are available to poll.
    /// </summary>
    public int QueueSize => _askNodeChannel.Reader.Count;
    public ICollection<Hash> AskedNodes => _askedNodes;

    private readonly ILogger? _logger;
    private readonly Lock _syncRoot = new();
    private readonly IDhtServer _dhtServer;
    private readonly IDhtUpdateRule? _updateRule;
    private readonly CancellationTokenSource _cts;
    private readonly CancellationTokenRegistration _ctr;
    private readonly TaskCompletionSource<DhtValue> _tcs;
    private readonly Channel<DhtNode.Distance> _askNodeChannel;
    private readonly HashSet<Hash> _askedNodes;
    private readonly Task[] _askNodeWorkers;
    private int _started;
    private int _activeTasks;
    private volatile bool _completed;
    private bool _isDisposed;
    public DhtValueFinder(
        IDhtServer dhtServer,
        Hash keyHash,
        FindValueParams @params,
        IDhtUpdateRule? updateRule = null,
        CancellationToken cancellationToken = default
    )
    {
        _logger = dhtServer.LoggerFactory?.CreateLogger(
            $"{nameof(DhtValueFinder)}|{keyHash.ToString(BytesEncoding.Base64)}"
        );
        _dhtServer = dhtServer;
        _updateRule = updateRule;
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _cts.CancelAfter(@params.Timeout);
        _ctr = _cts.Token.UnsafeRegister(CancellationCallback, this);
        _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _askNodeChannel = Channel.CreateUnboundedPrioritized<DhtNode.Distance>(new()
        {
            SingleReader = false,
            SingleWriter = true // SingleWriter because EnqueueDhtNode uses in lock statement
        });
        _askedNodes = new(32);
        _askNodeWorkers = new Task[@params.A];
        Request = new() { Key = keyHash, K = @params.K };

        for (int i = 0, count = _askNodeWorkers.Length; i < count; i++)
            _askNodeWorkers[i] = Task.CompletedTask;
    }
    public void StartLookup()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (Interlocked.CompareExchange(ref _started, 1, 0) != 0)
            throw new InvalidOperationException("The process of searching the DHT value started already.");

#if DEBUG
        _logger?.Debug("The process of searching the DHT value started.");
#endif

        foreach (DhtClient client in _dhtServer.Clients.Values)
        {
            if (client.DhtNode is not null)
                EnqueueDhtNode(client.DhtNode);
        }

        if (QueueSize > 0)
        {
            for (int i = 0, count = _askNodeWorkers.Length; i < count; i++)
                _askNodeWorkers[i] = AskNodeWorker();
        }
        else
        {
            DhtException ex = new("Clients list is empty.");

            if (_tcs.TrySetException(ex))
            {
                // Observe the exception as the task is used only for internal workings and might not be observed.
                _ = _tcs.Task.Exception;
            }

            StopLookup();

#if DEBUG
            _logger?.Debug(ex.Message);
#endif

            throw ex;
        }
    }
    private async Task AskNodeWorker()
    {
        ChannelReader<DhtNode.Distance> reader = _askNodeChannel.Reader;

        do
        {
            // If this method returns false, that means the channel was completed
            // and _tcs released already. We can finish this thread.
            if (!await reader.WaitToReadAsync().ConfigureAwait(false))
                return;

            Interlocked.Increment(ref _activeTasks);

            // If this method returns false, that means no nodes exist in the queue
            while (!_completed && reader.TryRead(out DhtNode.Distance? dhtNodeDistance))
            {
                // This method can add new nodes to the queue,
                // so we will enter in the new iteration of this circle (if the channel is not competed)
                await AskNextNode(dhtNodeDistance.DhtNode).ConfigureAwait(false);
            }
        }
        while (Interlocked.Decrement(ref _activeTasks) != 0 && !_completed);

        // If there are last task (_activeTasks == 0) and no nodes available for querying,
        // we cannot find the value, so we throw an exception.
        if (!_completed)
        {
            DhtException ex = new($"Value '{Request.Key.ToString(BytesEncoding.Base64)}' not found.");

            if (_tcs.TrySetException(ex))
            {
                StopLookup();

#if DEBUG
                _logger?.Debug("Value not found.");
#endif
            }
        }
    }
    private async ValueTask AskNextNode(DhtNode dhtNode)
    {
        Hash nodeId = dhtNode.IdShort.Id;

#if DEBUG
        _logger?.Trace($"Ask node {nodeId.ToString(BytesEncoding.Base64)}.");
#endif

        try
        {
            if (!_dhtServer.Clients.TryGetValue(nodeId, out DhtClient? dhtClient))
                dhtClient = _dhtServer.GetOrAddClient(dhtNode);

            using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
            cts.CancelAfter(ResponseTimeout);

            IDhtValueResult result = await dhtClient.FindValue(
                Request,
                cancellationToken: cts.Token
            ).ConfigureAwait(false);

            switch (result)
            {
                case DhtValueFound valueFound: OnValueFound(valueFound); break;
                case DhtValueNotFound valueNotFound: OnValueNotFound(valueNotFound); break;
                default:
#if DEBUG
                    _logger?.Debug(
                        $"An object with the type '{result.GetType().Name}' " +
                        $"was received on a find value query."
                    );
#endif
                    break;
            }
        }
        catch (OperationCanceledException)
        {
#if DEBUG
            _logger?.Trace($"Request to node {nodeId.ToString(BytesEncoding.Base64)} canceled.");
#endif
        }
        catch (AdnlException) { }
        catch (Exception e)
        {
            _logger?.Error(nameof(AskNextNode), e);
        }
    }
    private void OnValueFound(DhtValueFound valueFound)
    {
        DhtValue value = valueFound.Value;

        if (value.Check() && _updateRule?.CheckValue(ref value) != false && _tcs.TrySetResult(value))
        {
            StopLookup();
#if DEBUG
            _logger?.Debug("Value found.");
#endif
        }
    }
    private void OnValueNotFound(DhtValueNotFound valueNotFound)
    {
        IReadOnlyList<DhtNode> nodes = valueNotFound.Nodes.List;

        lock (_syncRoot)
        {
            for (int i = 0, count = nodes.Count; i < count; i++)
                EnqueueDhtNode(nodes[i]);
        }
    }
    private void EnqueueDhtNode(DhtNode dhtNode)
    {
        Hash dhtNodeKeyHash = dhtNode.IdShort.Id;

        if (!_askedNodes.Add(dhtNodeKeyHash))
        {
#if DEBUG
            _logger?.Trace($"DHT node '{dhtNodeKeyHash.ToString(BytesEncoding.Base64)}' asked already.");
#endif
            return;
        }

        try
        {
            if (dhtNode.VerifySign())
                _askNodeChannel.Writer.TryWrite(dhtNode.WithDistance(Request.Key));
        }
#if DEBUG
        catch (Ed25519Exception e)
        {

            _logger?.Debug(
                $"DHT node '{dhtNodeKeyHash.ToString(BytesEncoding.Base64)}' " +
                $"signature verification failed. Reason: {e.Message}."
            );
        }
#else
            catch (Ed25519Exception) { }
#endif
        catch (Exception e)
        {
            _logger?.Info(
                $"DHT node '{dhtNodeKeyHash.ToString(BytesEncoding.Base64)}' " +
                $"signature verification failed. Reason: {e.Message}."
            );
        }
    }
    private void StopLookup()
    {
        _completed = true;
        _cts.Cancel();
        _askNodeChannel.Writer.TryComplete();
    }
    private void Cancel()
    {
        if (_tcs.TrySetCanceled())
        {
            StopLookup();

#if DEBUG
            _logger?.Debug("The process of searching the DHT value canceled.");
#endif
        }
    }
    private static void CancellationCallback(object? state)
    {
        if (state is not DhtValueFinder dhtValueFinder)
            return;

        dhtValueFinder.Cancel();
    }
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            await _ctr.DisposeAsync().ConfigureAwait(false);
            Cancel();
            await Task.WhenAll(_askNodeWorkers).ConfigureAwait(false);

            _cts.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}