namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The set of flags that controls the type and behavior of <see cref="QuicApiTable.StreamShutdown"/>.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamShutdown.html"/>
[Flags]
public enum QuicStreamShutdownFlags
{
    /// <summary>
    /// Invalid option for <see cref="QuicApiTable.StreamShutdown"/>.
    /// </summary>
    None = 0,

    /// <summary>
    /// Indicates the app is gracefully shutting down the stream in the send direction.
    /// </summary>
    Graceful = 1,

    /// <summary>
    /// Indicates the app is abortively shutting down the stream in the send direction.
    /// </summary>
    AbortSend = 2,

    /// <summary>
    /// Indicates the app is abortively shutting down the stream in the receive direction.
    /// </summary>
    AbortReceive = 4,

    /// <summary>
    /// This flag is provided as a helper and is simply a logic OR of
    /// <see cref="AbortSend"/> and <see cref="AbortReceive"/>.
    /// </summary>
    Abort = 6,

    /// <summary>
    /// Indicates the app does not want to wait for the acknowledgment of the shutdown
    /// before getting the <see cref="QuicStreamEventType.ShutdownComplete"/> event.
    /// Only allowed for abortive shutdowns.
    /// </summary>
    Immediate = 8,

    /// <summary>
    /// Indicates that the stream shutdown should be processed immediately inline.
    /// This is only applicable for calls made within callbacks.
    /// WARNING: It can cause reentrant callbacks!
    /// </summary>
    Inline = 10
}