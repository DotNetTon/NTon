using System.Net;
using System.Net.Sockets;

namespace NTon.Adnl.Connections;

/// <summary>
/// Exposes an instrument for resolving a public IP endpoint.
/// </summary>
public interface IPublicIPResolver
{
    /// <summary>
    /// Resolves a public endpoint.
    /// </summary>
    /// <param name="socket">The IP socket of an ANDL server.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the public IP endpoint.</returns>
    Task<IPEndPoint> ResolveAsync(Socket socket, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resolves a public endpoint.
    /// </summary>
    /// <param name="ipEndPoint">The IP endpoint to bind by a socket.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the public IP endpoint.</returns>
    Task<IPEndPoint> ResolveAsync(IPEndPoint ipEndPoint, CancellationToken cancellationToken = default);
}