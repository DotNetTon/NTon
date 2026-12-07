using System.Threading.Channels;
using NTon.Adnl.DHT.TL;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.DHT;

internal class ValuePropagator : IAsyncDisposable
{
    public TimeSpan ResponseTimeout { get; init; } = TimeSpan.FromSeconds(2.5);

    private readonly ILogger? _logger;
    private readonly IDhtServer _dhtServer;
    private readonly int _nodesToPropagate;
    private readonly CancellationTokenSource _cts = new();
    private readonly Channel<DhtValue> _channel;
    private readonly Task[] _workers;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValuePropagator"/> class.
    /// </summary>
    /// <param name="dhtServer">The ADNL DHT server instance.</param>
    /// <param name="workersCount">The maximum number of DHT values that may be processed by the propagator concurrently.</param>
    /// <param name="nodesToPropagate">The maximum number of nearby DHT nodes to which the DHT value will be sent.</param>
    /// <param name="logger">The logger.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public ValuePropagator(
        IDhtServer dhtServer,
        int workersCount,
        int nodesToPropagate,
        ILogger? logger = null
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(workersCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodesToPropagate);

        _logger = logger;
        _dhtServer = dhtServer;
        _nodesToPropagate = nodesToPropagate;
        _channel = Channel.CreateUnbounded<DhtValue>(new()
        {
            AllowSynchronousContinuations = false,
            SingleWriter = false,
            SingleReader = workersCount == 1
        });
        _workers = new Task[workersCount];

        for (int i = 0; i < workersCount; i++)
            _workers[i] = PropagatorWorker();
    }
    public void Post(DhtValue value) => _channel.Writer.TryWrite(value);
    private async Task PropagatorWorker()
    {
        ChannelReader<DhtValue> reader = _channel.Reader;

        while (!_isDisposed)
        {
            if (!await reader.WaitToReadAsync().ConfigureAwait(false))
                continue;

            while (reader.TryRead(out DhtValue? value))
                await PropagateValue(value).ConfigureAwait(false);
        }
    }
    private async ValueTask PropagateValue(DhtValue value)
    {
        Hash valueKey = value.KeyDescription.Key.GetHash();
        List<DhtClient> clients = _dhtServer.Clients.GetNearestNodes(valueKey, _nodesToPropagate, x => x);

#if DEBUG
        _logger?.Debug(
            $"Propagating value '{valueKey.ToString(BytesEncoding.Base64)}' to {clients.Count} nodes."
        );
#endif

        for (int i = 0, count = clients.Count; i < count; i++)
        {
            DhtClient client = clients[i];
            using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
            cts.CancelAfter(ResponseTimeout);

            try
            {
                await client.StoreValue(value, cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                _logger?.Error(nameof(PropagateValue), e);
            }
        }
    }
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _channel.Writer.TryComplete();
            await _cts.CancelAsync().ConfigureAwait(false);
            await Task.WhenAll(_workers).ConfigureAwait(false);
            _cts.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}