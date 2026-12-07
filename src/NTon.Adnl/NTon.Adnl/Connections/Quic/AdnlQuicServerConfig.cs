using System.Net;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.Crypto;
using NTon.Utils;

namespace NTon.Adnl.Connections.Quic;

public record AdnlQuicServerConfig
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
    /// The MsQuic settings object.
    /// </summary>
    public QuicSettings QuicSettings { get; init; }

    /// <summary>
    /// The MsQuic settings object.
    /// </summary>
    /// <remarks>The default is 'ton'.</remarks>
    public string Alpn { get; init; } = AdnlQuicServer.DefaultAlpn;

    /// <summary>
    /// The receipt buffer size of the <see cref="FixedArrayPool{byte}"/>.
    /// </summary>
    /// <remarks>The default is 1048576 (1 MB).</remarks>
    public int ReceiveBufferSize { get; init; } = 1048576;

    /// <summary>
    /// The send buffer size of the <see cref="FixedArrayPool{byte}"/>.
    /// </summary>
    /// <remarks>The default is 1048576 (1 MB).</remarks>
    public int SendBufferSize { get; init; } = 1048576;

    /// <summary>
    /// The number of receipt buffers (byte arrays) used for <see cref="FixedArrayPool{byte}"/>.
    /// </summary>
    /// <remarks>The default is 5000.</remarks>
    public int ReceiveBufferPoolSize { get; init; } = 50;

    /// <summary>
    /// The number of send buffers (byte arrays) used for <see cref="FixedArrayPool{byte}"/>.
    /// </summary>
    /// <remarks>The default is 2000.</remarks>
    public int SendBufferPoolSize { get; init; } = 20;
}