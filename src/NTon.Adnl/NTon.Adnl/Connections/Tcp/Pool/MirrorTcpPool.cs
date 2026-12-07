using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Tcp;

/// <inheritdoc/>
/// <param name="addresses">A Lite servers address list.</param>
public class MirrorTcpPool : MirrorPool<AdnlTcpClient>, IAdnlTcpClientsPool<AdnlTcpClient>
{
    private readonly LiteServerAddress[] _addresses;
    private readonly AdnlTcpClientConfig? _config;
    private readonly SemaphoreSlim _semaphore = new(Environment.ProcessorCount, Environment.ProcessorCount);

    /// <summary>
    /// Initializes a new instance of the <see cref="MirrorTcpPool"/> class with an empty list of TCP ADNL clients.
    /// </summary>
    public MirrorTcpPool() => _addresses = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="MirrorTcpPool"/> class from a list of TCP ADNL clients.
    /// </summary>
    /// <param name="clients">The list of ADNL clients.</param>
    public MirrorTcpPool(IEnumerable<AdnlTcpClient> clients) : base(clients)
    {
        _addresses = new LiteServerAddress[Clients.Count];

        for (int i = 0; i < Clients.Count; i++)
            _addresses[i] = Clients[i].Address;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MirrorTcpPool"/> class from a list of TCP ADNL client addresses.
    /// </summary>
    /// <param name="addresses">The list of TCP ADNL client addresses.</param>
    /// <param name="config">The ADNL TCP connection settings. If not specified, default settings will be used.</param>
    public MirrorTcpPool(IEnumerable<LiteServerAddress> addresses, AdnlTcpClientConfig? config = null) : base()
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
    public Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        List<Task> tasks = new(_addresses.Length);

        for (int i = 0; i < _addresses.Length; i++)
            tasks.Add(ConnectAsync(_addresses[i], cancellationToken));

        return Task.WhenAll(tasks);
    }
}