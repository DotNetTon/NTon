using System.Net;
using System.Net.Sockets;

namespace NTon.Adnl.Connections;

public abstract class PublicIPResolver : IPublicIPResolver
{
    public abstract Task<IPEndPoint> ResolveAsync(Socket socket, CancellationToken cancellationToken = default);
    public abstract Task<IPEndPoint> ResolveAsync(IPEndPoint ipEndPoint, CancellationToken cancellationToken = default);
    protected static bool IsLocalhost(Socket socket, out IPEndPoint ipEndPoint)
    {
        if (socket.LocalEndPoint is null)
            throw new ArgumentException("Socket doesn't have a local endpoint.", nameof(socket));

        if (socket.LocalEndPoint is not IPEndPoint endPoint)
        {
            throw new ArgumentException(
                $"The socket must have a local endpoint that is assigned by the '{nameof(IPEndPoint)}'. " +
                $"Actual is '{socket.LocalEndPoint.GetType().Name}'.",
                nameof(socket)
            );
        }

        ipEndPoint = endPoint;

        return IsLocalhost(endPoint);
    }
    protected static bool IsLocalhost(IPEndPoint ipEndPoint)
        => ipEndPoint.Address.Equals(IPAddress.Loopback);
}