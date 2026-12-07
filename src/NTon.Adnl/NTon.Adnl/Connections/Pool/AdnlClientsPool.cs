using System.Collections.Immutable;
using NTon.Adnl.Queries;
using NTon.Adnl.TL;

namespace NTon.Adnl.Connections;

/// <summary>
/// Represents a pool of ADNL clients.
/// </summary>
/// <typeparam name="TClient">The type of an ADNL client.</typeparam>
public abstract class AdnlClientsPool<TClient> : IAdnlClientsPool<TClient>
    where TClient : IAdnlClient
{
    public virtual bool IsConnected => !_isDisposed && Clients.Count > 0;

    /// <inheritdoc cref="QueryManager.Count"/>
    public virtual int CountQueries => Clients.Sum(x => x.QueryManager.Count);
    public IReadOnlyList<TClient> Clients { get; private set; }

    public event IAdnlClient.DisconnectEvent OnDisconnect = delegate { };

    protected readonly Lock SyncRoot = new();
    private ImmutableList<TClient> _clients;
    private bool _isDisposed = false;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdnlClientsPool{TClient}"/> class with an empty list of ADNL clients.
    /// </summary>
    public AdnlClientsPool()
    {
        _clients = [];
        Clients = _clients.AsReadOnly();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AdnlClientsPool{TClient}"/> class from a list of ADNL clients.
    /// </summary>
    /// <param name="clients">The list of ADNL clients.</param>
    public AdnlClientsPool(IEnumerable<TClient> clients)
    {
        lock (SyncRoot)
        {
            ImmutableList<TClient>.Builder builder = ImmutableList<TClient>.Empty.ToBuilder();

            foreach (TClient client in clients)
            {
                if (!builder.Contains(client))
                {
                    builder.Add(client);
                    AfterAddClient(client);
                }
            }

            _clients = builder.ToImmutableList();
            Clients = _clients.AsReadOnly();
        }
    }
    public bool AddClient(TClient client)
    {
        if (!_isDisposed)
        {
            lock (SyncRoot)
            {
                if (!_clients.Contains(client))
                {
                    _clients = _clients.Add(client);
                    Clients = _clients.AsReadOnly();
                    AfterAddClient(client);

                    return true;
                }
            }

            return false;
        }

        throw new ObjectDisposedException(GetType().Name);
    }
    public bool RemoveClient(TClient client)
    {
        if (!_isDisposed)
        {
            lock (SyncRoot)
            {
                int index = _clients.IndexOf(client);

                if (index != -1)
                {
                    _clients = _clients.RemoveAt(index);
                    Clients = _clients.AsReadOnly();
                    AfterRemoveClient(client, index);

                    return true;
                }
            }

            return false;
        }

        throw new ObjectDisposedException(GetType().Name);
    }

    /// <inheritdoc cref="AdnlClient.SendMessage(ITLSchema, CancellationToken)"/>
    internal abstract Task SendMessage(ITLSchema message, CancellationToken cancellationToken = default);
    public abstract Task<Q> ExecuteQuery<Q>(ITLSchema request, Hash? queryId = null, CancellationToken cancellationToken = default)
        where Q : IDeserializableTLSchema;
    public Task SendCustom(ITLSchema data, CancellationToken cancellationToken = default)
        => SendMessage(new AdnlCustom { Data = new(data) }, cancellationToken);

    /// <summary>
    /// The callback, which will be called after successful adding the ADNL client using the <see cref="AddClient(TClient)"/> method.
    /// </summary>
    /// <param name="client">The added ADNL client.</param>
    protected virtual void AfterAddClient(IAdnlClient client)
    {
        client.OnDisconnect += RaiseOnDisconnect;
    }

    /// <summary>
    /// The callback, which will be called after successful removing the ADNL client using the <see cref="RemoveClient(TClient)"/> method.
    /// </summary>
    /// <param name="client">The added ADNL client.</param>
    /// <param name="index">The index of the ADNL client in the pool's client list before removing.</param>
    protected virtual void AfterRemoveClient(IAdnlClient client, int index)
    {
        client.OnDisconnect -= RaiseOnDisconnect;
    }

    /// <summary>
    /// Raises the event <see cref="OnDisconnect"/>.
    /// </summary>
    /// <param name="client">The ADNL client that was disconnected.</param>
    /// <param name="exception">The error occurred on disconnect.</param>
    protected virtual void RaiseOnDisconnect(IAdnlClient client, Exception? exception)
        => OnDisconnect(client, exception);
    public void Disconnect()
    {
        throw new NotImplementedException();
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        lock (SyncRoot)
        {
            for (int i = 0; i < _clients.Count; i++)
                _clients[i].Dispose();

            _clients = [];
            Clients = _clients.AsReadOnly();
        }
    }
}