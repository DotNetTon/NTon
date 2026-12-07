namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The flags that control the behavior of the shutdown.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/RegistrationShutdown.html"/>
[Flags]
public enum QuicConnectionShutdownFlags
{
    /// <summary>
    /// The connection is shutdown gracefully and informs the peer.
    /// </summary>
    None = 0,

    /// <summary>
    /// The connection is immediately shutdown without informing the peer.
    /// </summary>
    Silent = 1
}