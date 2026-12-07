using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// Server side only, this object provides the interface for an app to accept incoming connections from clients.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/API.html#listener"/>
public interface IMsQuicListener : IDisposable
{
    IMsQuicRegistration Registration { get; }
    SslApplicationProtocol Alpn { get; }
    IMsQuicConfiguration ListenerConfiguration { get; }
    IMsQuicConfiguration ConnectionConfiguration { get; }
    bool DosModeEnabled { get; }
    void Start(QuicAddr localEndPoint);
    ValueTask<IMsQuicConnection> AcceptConnection(CancellationToken cancellationToken = default);

    /// <remarks>
    /// This method should be here because cannot connect to a remote party without an initialized listener.
    /// </remarks>
    Task<IMsQuicConnection> ConnectTo(
        PublicKey expectedPublicKey,
        IPEndPoint remoteEndPoint,
        CancellationToken cancellationToken = default
    );
}