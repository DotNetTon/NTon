namespace NTon.Adnl.Connections.Quic.Interop;

public enum QuicStreamEventType
{
    /// <summary>
    /// This event is delivered when the StreamStart operation completes.
    /// The accompanying payload contains data to indicate whether the operation succeeded or failed.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_start_complete"/>
    StartComplete = 0,

    /// <summary>
    /// Data received on an open stream is primarily delivered to the application through this event.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_receive"/>
    Receive = 1,

    /// <summary>
    /// Indicates that MsQuic has completed a <see cref="QuicApiTable.StreamSend"/> operation initiated by the application.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_send_complete"/>
    SendComplete = 2,

    /// <summary>
    /// Indicates that the send direction of the stream from the peer has been shutdown and no further data is expected to be received on this stream.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_peer_send_shutdown"/>
    PeerSendShutdown = 3,

    /// <summary>
    /// Indicates that the peer has aborted <see cref="QuicApiTable.StreamSend"/> operation.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_peer_send_aborted"/>
    PeerSendAborted = 4,

    /// <summary>
    /// Indicates that the peer has aborted receiving data.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_peer_receive_aborted"/>
    PeerReceiveAborted = 5,

    /// <summary>
    /// This event is raised when the send direction of the stream to the peer has been shutdown and no further data can be sent on this stream.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_send_shutdown_complete"/>
    SendShutdownComplete = 6,

    /// <summary>
    /// This event indicates that the stream has been completely shutdown.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_shutdown_complete"/>
    ShutdownComplete = 7,

    /// <summary>
    /// MsQuic indicates the ideal send buffer size to the application through this event, so as not to idle the connection.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_ideal_send_buffer_size"/>
    IdealSendBufferSize = 8,

    /// <summary>
    /// This event is raised when a peer has provided sufficient flow control to accept a new stream.
    /// See <see href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamStart.html">StreamStart</see> for additional information.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_peer_accepted"/>
    PeerAccepted = 9,

    /// <summary>
    /// This event is raised when a stream is shutdown due to packet loss.
    /// See <see href="https://microsoft.github.io/msquic/msquicdocs/docs/Streams.html#Cancel_On_Loss">Cancel on Loss</see> for further details.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_cancel_on_loss"/>
    CancelOnLoss = 10,

    /// <summary>
    /// This event is raised when a stream using app-provided receive buffers runs out of receive buffer space.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#quic_stream_event_receive_buffer_needed"/>
    ReceiveBufferNeeded = 11
}