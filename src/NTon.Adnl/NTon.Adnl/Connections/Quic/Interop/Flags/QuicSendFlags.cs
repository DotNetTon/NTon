namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The set of flags the controls the behavior of <see cref="QuicApiTable.StreamSend"/>.
/// </summary>
[Flags]
public enum QuicSendFlags
{
    /// <summary>
    /// No special behavior. Data is not allowed in 0-RTT by default.
    /// </summary>
    None = 0,

    /// <summary>
    /// Indicates that the data is allowed to be sent in 0-RTT (if available).
    /// Makes no guarantee the data will be sent in 0-RTT.
    /// Additionally, even if 0-RTT keys are available the data may end up being sent in 1-RTT for multiple reasons.
    /// </summary>
    Allow0Rtt = 1,

    /// <summary>
    /// Indicates that the stream should asynchronously start (equivalent to calling <see cref="QuicApiTable.StreamStart"/>).
    /// </summary>
    Start = 2,

    /// <summary>
    /// Indicates the stream send is the last or final data to be sent on the stream and should be gracefully shutdown
    /// (equivalent to calling <see cref="QuicApiTable.StreamShutdown"/> with the <see cref="QuicStreamShutdownFlags.Graceful"/> flag).
    /// </summary>
    Fin = 4,

    /// <summary>
    /// Unused and ignored for <see cref="QuicApiTable.StreamSend"/>.
    /// </summary>
    DgramPriority = 8,

    /// <summary>
    /// Provides a hint to MsQuic to indicate the data does not need to be sent immediately, likely because more is soon to follow.
    /// </summary>
    DelaySend = 16,

    /// <summary>
    /// Informs MsQuic to irreversibly mark the associated stream to be canceled when packet loss has been detected on it.
    /// I.e., all sends on a given stream are subject to this behavior from the moment the flag has been supplied for the first time.
    /// </summary>
    CancelOnLoss = 32,

    /// <summary>
    /// Unused and ignored for <see cref="QuicApiTable.StreamSend"/> for now.
    /// </summary>
    CancelOnBlocked = 64
}