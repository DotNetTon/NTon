using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Tcp;

/// <summary>
/// Exposes an untyped (type of an ADNL client) pool of ADNL clients via TCP protocol.
/// </summary>
public interface IAdnlTcpClientsPool : IAdnlClientsPool
{
    /// <summary>
    /// Connects to the remote party.
    /// </summary>
    /// <param name="address">The remote Lite server address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the result of connection establishment.</returns>
    Task<bool> ConnectAsync(LiteServerAddress address, CancellationToken cancellationToken = default);
}

/// <summary>
/// Exposes an typed pool of ADNL clients via TCP protocol.
/// </summary>
/// <typeparam name="TClient">The type of an ADNL client.</typeparam>
public interface IAdnlTcpClientsPool<TClient> : IAdnlTcpClientsPool
    where TClient : IAdnlTcpClient;