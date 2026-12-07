namespace NTon.Adnl.Connections;

/// <summary>
/// Exposes an untyped (type of an ADNL client) pool of ADNL clients.
/// </summary>
public interface IAdnlClientsPool : IDisposable { }

/// <summary>
/// Exposes a typed pool of ADNL clients.
/// </summary>
/// <typeparam name="TClient">The type of an ADNL client.</typeparam>
public interface IAdnlClientsPool<TClient> : IAdnlClientsPool
    where TClient : IAdnlClient
{
    /// <summary>
    /// The list of the pool's clients.
    /// </summary>
    IReadOnlyList<TClient> Clients { get; }

    /// <summary>
    /// Adds the ADNL client to the pool.
    /// </summary>
    /// <param name="client">The ADNL client to add.</param>
    /// <returns><see cref="bool">true</see> if the client added to the pool; otherwise, <see cref="bool">false</see>.</returns>
    /// <exception cref="ObjectDisposedException"/>
    bool AddClient(TClient client);

    /// <summary>
    /// Removes the ADNL client from the pool.
    /// </summary>
    /// <param name="client">The ADNL client to remove.</param>
    /// <returns><see cref="bool">true</see> if the client removed from the pool; otherwise, <see cref="bool">false</see>.</returns>
    /// <exception cref="ObjectDisposedException"/>
    bool RemoveClient(TClient client);
}