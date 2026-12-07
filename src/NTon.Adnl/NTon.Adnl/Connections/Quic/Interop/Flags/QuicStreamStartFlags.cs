namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The set of flags the controls the behavior of <see cref="QuicApiTable.StreamStart"/>.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamStart.html"/>
[Flags]
public enum QuicStreamStartFlags
{
    /// <summary>
    /// No special behavior. Executes as a blocking call, returning only after the operation has completed.
    /// The peer is not informed of the stream starting until the app sends data.
    /// </summary>
    None = 0x0000,

    /// <summary>
    /// Indicates that the peer should be immediately informed of the stream opening
    /// (or at least as soon as flow control allows) and not wait for any data to be sent first.
    /// </summary>
    Immediate = 0x0001,

    /// <summary>
    /// Only opens the stream if flow control (from the peer) allows.
    /// If the stream count limit has currently been reached the start will fail with <see cref="QuicStatusCode.StreamLimitReached"/>.
    /// </summary>
    FailBlocked = 0x0002,

    /// <summary>
    /// Causes the stream to immediate shutdown (abortive) if the start operation fails.
    /// </summary>
    ShutdownOnFail = 0x0004,

    /// <summary>
    /// Indicates the app wants the <see cref="QuicStreamEventType.PeerAccepted"/> event to be delivered
    /// if the stream isn't initially accepted (allowed by flow control) at start completion.
    /// </summary>
    IndicatePeerAccept = 0x0008,
    PriorityWork = 0x0010
}