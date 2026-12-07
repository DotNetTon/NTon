using System.Net;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Logging;

namespace NTon.Adnl.Connections.Udp;

/// <summary>
/// Represents an ADNL UDP server.
/// </summary>
public interface IAdnlUdpServer : IAsyncDisposable
{
    /// <summary>
    /// The start time (Unix timestamp) of this server.
    /// </summary>
    int StartTime { get; }

    /// <summary>
    /// The local endpoint that was bound to the server.
    /// </summary>
    IPEndPoint LocalEndPoint { get; }

    /// <summary>
    /// The public endpoint that was bound to the server.
    /// </summary>
    IPEndPoint PublicEndPoint { get; }

    /// <summary>
    /// <para>The ADNL UDP server key pair.</para>
    /// <para>It is only used for decrypting incoming root packets from peers.</para>
    /// </summary>
    AdnlEd25519KeyPair Keys { get; }

    /// <summary>
    /// The node information of this server (self node information).
    /// </summary>
    AdnlNode AdnlNode { get; }

    /// <summary>
    /// The logger factory.
    /// </summary>
    ILoggerFactory? LoggerFactory { get; }

    /// <summary>
    /// <para>Starts this server.</para>
    /// <para>
    /// This method starts listening to the UDP socket and
    /// detects its <see cref="PublicEndPoint">public IP endpoint</see> and
    /// creates <see cref="AdnlNode">ADNL node information</see> based on this public IP endpoint.
    /// </para>
    /// </summary>
    /// <returns><see cref="bool">true</see>, if this method was called first time; otherwise, <see cref="bool">false</see>.</returns>
    Task<bool> Start();
}

/// <summary>
/// Exposes an ADNL UDP server that
/// allows communication with a remote peer in a specific protocol, such as DHT or overlay.
/// </summary>
/// <typeparam name="TClient">The type of the ADNL UDP client that this server operates.</typeparam>
public interface IAdnlUdpServer<TClient> : IAdnlUdpServer
    where TClient : AdnlUdpClient<TClient>
{
    /// <summary>
    /// The list of the clients of this server.
    /// </summary>
    AdnlUdpClientsList<TClient> Clients { get; }

    /// <summary>
    /// Gets a client by its peer node information or creates a new one
    /// if it does not exist in the <see cref="Clients">client list</see>.
    /// </summary>
    /// <param name="peerNode"><inheritdoc cref="IAdnlUdpClient.Node" path="/summary"/></param>
    /// <param name="addressIndex">The address's index in peer node information, which will be used to connect.</param>
    /// <returns>The client instance.</returns>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    TClient GetOrAddClient(IAdnlNode peerNode, int addressIndex = 0);
}