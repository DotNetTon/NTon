using NTon.TonClient.DataStreams;
using NTon.TonClient.LiteClient.Hooks;
using NTon.TonClient.LiteClient.TL;
using NTon.Utils;

namespace NTon.TonClient.LiteClient;

public abstract class LiteClientDataStream(ILiteClient client) : IDataStream
{
    public ILiteClient Client { get; } = client;
    ITonClient IDataStream.Client => Client;
    public bool Started => _started != 0;

    public event IDataStream.ErrorEvent OnError = delegate { };

    private readonly AsyncLock _locker = new();
    private int _started = 0;
    private MasterchainInfoHook? _mcHook;
    private bool _isDisposed;
    public virtual async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (!_isDisposed)
        {
            if (Interlocked.CompareExchange(ref _started, 1, 0) == 1)
                return;

            if (!Client.TryGetHook(out _mcHook))
            {
                _mcHook = new(Client);
                Client.AddHook(_mcHook);
            }

            _mcHook.OnUpdate += OnUpdateMasterchainInfo;

            await _mcHook.StartAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            throw new ObjectDisposedException(GetType().FullName);
        }
    }
    public virtual Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (Interlocked.CompareExchange(ref _started, 0, 1) != 0)
        {
            MasterchainInfoHook? hook = _mcHook;

            if (hook != null)
                hook.OnUpdate -= OnUpdateMasterchainInfo;
        }

        return Task.CompletedTask;
    }
    private async void OnUpdateMasterchainInfo(IMasterchainInfo masterchainInfo)
    {
        using (await _locker.LockAsync().ConfigureAwait(false))
        {
            if (!_isDisposed)
            {
                try
                {
                    await RequestData(masterchainInfo).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    OnError(ex);
                }
            }
        }
    }
    protected abstract Task RequestData(IMasterchainInfo masterchainInfo);
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            await StopAsync().ConfigureAwait(false);
        }

        await DisposeAsyncCore().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
    protected abstract ValueTask DisposeAsyncCore();
}