using System.Net;
using System.Net.Sockets;
using NTon.Adnl.Crypto;

namespace NTon.Adnl.Connections.Udp;

public record AdnlUdpServerConfig
{
    /// <summary>
    /// The server keys.
    /// </summary>
    /// <remarks>The default is a random key pair.</remarks>
    public AdnlEd25519KeyPair ServerKeys { get; init; } = new();

    /// <summary>
    /// The server's endpoint.
    /// </summary>
    /// <remarks>The default is <see cref="IPAddress.Any"/> with 0 port.</remarks>
    public AdnlSocketEndPoint EndPoint { get; init; } = new();

    /// <summary>
    /// The maximum number of UDP packets that may be processed by the server concurrently.
    /// </summary>
    /// <remarks>The default is <see cref="Environment.ProcessorCount"/> / 2.</remarks>
    public int MaxDegreeOfParallelism { get; init; } = GetDefaultDegreeOfParallelism();

    /// <summary>
    /// The receipt buffer size of the <see cref="Socket"/>.
    /// </summary>
    /// <remarks>The default is 1048576 (1 MB).</remarks>
    public int ReceiveBufferSize { get; init; } = 1048576;

    /// <summary>
    /// The send buffer size of the <see cref="Socket"/>.
    /// </summary>
    /// <remarks>The default is 1048576 (1 MB).</remarks>
    public int SendBufferSize { get; init; } = 1048576;

    /// <summary>
    /// The number of buffers (byte arrays) used for receiving UDP packets.
    /// </summary>
    /// <remarks>The default is 5000.</remarks>
    public int ReceiveBufferPoolSize { get; init; } = 5000;

    /// <summary>
    /// The number of buffers (byte arrays) used for sending UDP packets.
    /// </summary>
    /// <remarks>The default is 2000.</remarks>
    public int SendBufferPoolSize { get; init; } = 2000;

#if DEBUG
    public IPacketDumpFactory? PacketDumpFactory { get; init; }
#endif
    private static int GetDefaultDegreeOfParallelism() => Environment.ProcessorCount * 2;
}