using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Hooks;

public class MasterchainInfoHook : LiteClientHook, IDisposable
{
    public bool Started { get; private set; }

    /// <summary>
    /// Represents the method that will handle the <see cref="OnUpdate"/> event of an <see cref="MasterchainInfoHook"/>.
    /// </summary>
    /// <param name="masterchainInfo">The received masterchain information.</param>
    public delegate void UpdateEvent(MasterchainInfo masterchainInfo);

    /// <summary>
    /// Occurs when the new masterchain information is recevied.
    /// </summary>
    public event UpdateEvent OnUpdate = delegate { };

    /// <summary>
    /// Represents the method that will handle the <see cref="OnError"/> event of an <see cref="MasterchainInfoHook"/>.
    /// </summary>
    /// <param name="exception">The thrown exception.</param>
    public delegate void ErrorEvent(Exception exception);

    /// <summary>
    /// Occurs when an internal error occurs during the process of receiving masterchain information.
    /// </summary>
    public event ErrorEvent OnError = delegate { };

    /// <summary>
    /// The latest masterchain information.
    /// </summary>
    public MasterchainInfo MasterchainInfo { get; private set; }

    /// <summary>
    /// The timeout of awaiting masterchain information.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);
    public bool AddPrefix { get; set; }

    private readonly ILiteClient _client;
    private bool _isDisposed;
    public MasterchainInfoHook(ILiteClient client)
    {
        _client = client;
        MasterchainInfo = new MasterchainInfo
        {
            Init = new()
            {
                Workchain = 0,
                FileHash = Hash.Zero,
                RootHash = Hash.Zero
            },
            StateRootHash = Hash.Zero,
            Last = new()
            {
                SeqNo = 0,
                FileHash = Hash.Zero,
                RootHash = Hash.Zero,
                Shard = 0,
                Workchain = 0
            }
        };
    }
    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (!_isDisposed)
        {
            if (Started)
                return;

            await LoadMasterchainInfo(cancellationToken).ConfigureAwait(false);

            _ = Task.Run(ReadLoop, CancellationToken.None);
            Started = true;
        }
        else
        {
            throw new ObjectDisposedException(nameof(MasterchainInfoHook));
        }
    }
    public void Stop() => Started = false;
    private async Task ReadLoop()
    {
        while (Started)
            await LoadMasterchainInfo(CancellationToken.None).ConfigureAwait(false);
    }
    private async Task LoadMasterchainInfo(CancellationToken cancellationToken)
    {
        uint requestSeqNo = MasterchainInfo.Last.SeqNo + 1;

        try
        {
            MasterchainInfo = await _client.ExecuteQueryAsync(
                GetMasterchainInfo.Instance,
                new WaitMasterchainSeqno
                {
                    SeqNo = requestSeqNo,
                    Timeout = Timeout
                },
                cancellationToken
            ).ConfigureAwait(false);

            OnUpdate(MasterchainInfo);
        }
        catch (Exception e)
        {
            OnError(e);
        }
    }
    public override async Task<TResponse?> HookRequest<TResponse>(
        ILiteServerRequest<TResponse> request,
        IQueryPrefix? prefix = null,
        CancellationToken cancellationToken = default
    ) where TResponse : default
    {
        if (Started)
        {
            /*if (request is GetMasterchainInfo)
            {
                if (prefix == null)
                    return MasterchainInfo;
            }
            else */if (AddPrefix && prefix == null && request is not SendMessage)
            {
                return await _client.ExecuteQueryAsync(
                    request,
                    new WaitMasterchainSeqno
                    {
                        SeqNo = MasterchainInfo.Last.SeqNo,
                        Timeout = Timeout
                    },
                    cancellationToken
                ).ConfigureAwait(false);
            }
        }

        return default;
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
            return;

        _isDisposed = true;
        Stop();
    }
}