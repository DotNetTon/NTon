namespace NTon.Adnl.Connections;

/// <summary>
/// Represent a pool of ADNL connections in which messages to remote parties are sent using <see href="https://en.wikipedia.org/wiki/Round-robin_scheduling">Round Robin scheduling</see>.
/// </summary>
/// <inheritdoc/>
public class RoundRobinPool<TClient> : AdnlClientsPool<TClient>
    where TClient : AdnlClient
{
    /// <summary>
    /// The index of the ADNL connection to which the next message will be sent.
    /// </summary>
    public int NextClientIndex { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RoundRobinPool{TClient}"/> class with an empty list of ADNL clients.
    /// </summary>
    public RoundRobinPool() : base() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RoundRobinPool{TClient}"/> class from a list of ADNL clients.
    /// </summary>
    /// <param name="clients">The list of ADNL clients.</param>
    public RoundRobinPool(IEnumerable<TClient> clients) : base(clients) { }
    internal override Task SendMessage(ITLSchema message, CancellationToken cancellationToken = default)
        => GetNextConnection().SendMessage(message, cancellationToken);
    public override Task<T> ExecuteQuery<T>(ITLSchema request, Hash? queryId = null, CancellationToken cancellationToken = default)
        => GetNextConnection().ExecuteQuery<T>(request, queryId, cancellationToken);

    /// <summary>
    /// Returns the next connection to execute query.
    /// </summary>
    /// <returns>The next connection.</returns>
    protected virtual AdnlClient GetNextConnection()
    {
        lock (SyncRoot)
        {
            AdnlClient connection = Clients[NextClientIndex];

            if (++NextClientIndex == Clients.Count)
                NextClientIndex = 0;

            return connection;
        }
    }
    protected override void AfterRemoveClient(IAdnlClient client, int index)
    {
        base.AfterRemoveClient(client, index);

        if (index < NextClientIndex)
            NextClientIndex--;
    }
}