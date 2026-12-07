using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonStream.V1.DataStreams;

public abstract class TonStreamStream(TonStreamClient tonStreamClient) : IDataStream
{
    public TonStreamClient Client { get; } = tonStreamClient;
    ITonClient IDataStream.Client => Client;
    public bool Started { get; private set; }

    public event IDataStream.ErrorEvent OnError = delegate { };

    private bool _isDisposed;
    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (Started)
            return;

        await SubscribeData(cancellationToken).ConfigureAwait(false);
        Started = true;
    }
    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (!Started)
            return;

        await UnsubscribeData(cancellationToken).ConfigureAwait(false);
        Started = false;
    }
    protected abstract Task SubscribeData(CancellationToken cancellationToken);
    protected abstract Task UnsubscribeData(CancellationToken cancellationToken);
    protected void PostError(Exception ex) => OnError(ex);
    public async ValueTask DisposeAsync()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        await StopAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
}