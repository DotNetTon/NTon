using System.Net;
using System.Net.Sockets;

namespace NTon.Adnl.Connections;

/// <summary>
/// Represents an instrument for resolving a public endpoint via "icanhazip" service using the <see cref="HttpClient"/>.
/// </summary>
/// <param name="secureRequest">If <see cref="bool">true</see>, the instrument will make a secure (HTTPS) request; otherwise, insecure (HTTP).</param>
public class IcanhazipIPResolver(bool secureRequest = true) : PublicIPResolver
{
    public const string DomainName = "icanhazip.com";
    public static IcanhazipIPResolver Instance { get; }
    private readonly string _url = $"{(secureRequest ? "https" : "http")}://{DomainName}/";
    static IcanhazipIPResolver() => Instance = new();
    public override Task<IPEndPoint> ResolveAsync(Socket socket, CancellationToken cancellationToken = default)
    {
        if (socket.ProtocolType != ProtocolType.Tcp)
            throw new ArgumentException("The socket should be of the TCP protocol.", nameof(socket));

        return IsLocalhost(socket, out IPEndPoint ipEndPoint)
            ? Task.FromResult(ipEndPoint)
            : ResolveAsync(ipEndPoint, cancellationToken);
    }
    public override async Task<IPEndPoint> ResolveAsync(IPEndPoint ipEndPoint, CancellationToken cancellationToken = default)
    {
        if (IsLocalhost(ipEndPoint))
            return ipEndPoint;

        using HttpClient client = new(new SocketsHttpHandler
        {
            MaxConnectionsPerServer = 1,
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            ConnectTimeout = TimeSpan.FromSeconds(5),
            ResponseDrainTimeout = TimeSpan.FromSeconds(5),
            AllowAutoRedirect = false,
            ConnectCallback = async (context, ct) =>
            {
                Socket socket = new(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                socket.Bind(new IPEndPoint(ipEndPoint.Address, 0));

                try
                {
                    await socket.ConnectAsync(context.DnsEndPoint, ct).ConfigureAwait(false);

                    return new NetworkStream(socket, true);
                }
                catch
                {
                    socket.Dispose();

                    throw;
                }
            }
        });

        string ipAddressString = await client.GetStringAsync(_url, cancellationToken).ConfigureAwait(false);

        return new(IPAddress.Parse(ipAddressString.Trim()), ipEndPoint.Port);
    }
}