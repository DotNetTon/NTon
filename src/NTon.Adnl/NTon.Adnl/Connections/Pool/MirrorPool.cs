using NTon.Adnl.Queries;

namespace NTon.Adnl.Connections;

/// <summary>
/// Represent a pool of ADNL connections in which messages to remote parties are sent using mirror scheduling.
/// <para>
/// Mirror scheduling - each message will be sent to all remote parties in the pool.
/// The response to the message will be returned from the first connection that returns a result the fastest.
/// </para>
/// </summary>
/// <inheritdoc/>
public class MirrorPool<TClient> : AdnlClientsPool<TClient>
    where TClient : AdnlClient
{
    public override int CountQueries => _queries.Count;

    /// <summary>
    /// The list of active queries.
    /// </summary>
    private readonly HashSet<Hash> _queries = [];
    private readonly Lock _queriesLock = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="MirrorPool{TClient}"/> class with an empty list of ADNL clients.
    /// </summary>
    public MirrorPool() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="MirrorPool{TClient}"/> class from a list of ADNL clients.
    /// </summary>
    /// <param name="clients">The list of ADNL clients.</param>
    public MirrorPool(IEnumerable<TClient> clients) : base(clients) { }
    public override async Task<Q> ExecuteQuery<Q>(ITLSchema request, Hash? queryId = null, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TClient> connections = Clients;

        if (connections.Count == 0)
            throw new InvalidOperationException("Pool is empty.");

        MultiQueryCompletion<Q> queryCompletion = new(connections.Count);
        queryId ??= Hash.CreateRandom();

        lock (_queriesLock)
        {
            if (!_queries.Add(queryId))
                throw new InvalidOperationException($"Query with ID '{queryId}' already exists.");
        }

        try
        {
            for (int i = 0; i < connections.Count; i++)
                queryCompletion.TrackTask(connections[i].ExecuteQuery<Q>(request, queryId, cancellationToken));

            return await queryCompletion.WaitCompletionAsync();
        }
        finally
        {
            lock (_queriesLock)
                _queries.Remove(queryId);
        }
    }
    internal override Task SendMessage(ITLSchema message, CancellationToken cancellationToken = default)
    {
        Task[] tasks = new Task[Clients.Count];

        for (int i = 0; i < tasks.Length; i++)
            tasks[i] = Clients[i].SendMessage(message, cancellationToken);

        return Task.WhenAll(tasks);
    }
}