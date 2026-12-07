using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Tcp;

/// <inheritdoc/>
/// <param name="addresses">A Lite servers address list.</param>
public class RoundRobinTcpPool : RoundRobinPool<AdnlTcpClient>, IAdnlTcpClientsPool<AdnlTcpClient>
{
    private readonly LiteServerAddress[] _addresses;
    private readonly AdnlTcpClientConfig? _config;
    private readonly SemaphoreSlim _semaphore = new(Environment.ProcessorCount, Environment.ProcessorCount);

    /// <summary>
    /// Initializes a new instance of the <see cref="RoundRobinTcpPool"/> class with an empty list of TCP ADNL clients.
    /// </summary>
    public RoundRobinTcpPool() => _addresses = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="RoundRobinTcpPool"/> class from a list of TCP ADNL clients.
    /// </summary>
    /// <param name="clients">The list of ADNL TCP clients.</param>
    public RoundRobinTcpPool(IEnumerable<AdnlTcpClient> clients) : base(clients)
    {
        _addresses = new LiteServerAddress[Clients.Count];

        for (int i = 0; i < Clients.Count; i++)
            _addresses[i] = Clients[i].Address;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RoundRobinTcpPool"/> class from a list of TCP ADNL client addresses.
    /// </summary>
    /// <param name="addresses">The list of TCP ADNL client addresses.</param>
    /// <param name="config">The ADNL TCP client configuration. If not specified, default settings will be used.</param>
    public RoundRobinTcpPool(IEnumerable<LiteServerAddress> addresses, AdnlTcpClientConfig? config = null) : base()
    {
        _addresses = [.. addresses];
        _config = config;
    }
    public async Task<bool> ConnectAsync(LiteServerAddress address, CancellationToken cancellationToken = default)
    {
        if (Clients.Any(x => x.Address.Equals(address)))
            return false;

        AdnlTcpClient client = new(address, _config);

        try
        {
            await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            await client.ConnectAsync(cancellationToken).ConfigureAwait(false);

            if (AddClient(client))
                return true;
        }
        catch { }
        finally
        {
            _semaphore.Release();
        }

        client.Dispose();

        return false;
    }

    /// <summary>
    /// Connects to all remote parties.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        List<Task> tasks = new(_addresses.Length);

        for (int i = 0; i < _addresses.Length; i++)
            tasks.Add(ConnectAsync(_addresses[i], cancellationToken));

        await Task.WhenAll(tasks).ConfigureAwait(false);
    }
}