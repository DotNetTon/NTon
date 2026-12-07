namespace NTon.Adnl.Connections.Quic.Interop;

public enum QuicConnectionEventType
{
    /// <summary>
    /// This event is delivered when the handshake has completed.
    /// This means the peer has been securely authenticated.
    /// This happens after one full round trip on the client side.
    /// The server side considers the handshake complete once the client responds after this.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_connected"/>
    Connected = 0,

    /// <summary>
    /// This event is delivered whenever the transport (e.g. QUIC layer) determines the connection has been terminated.
    /// This can happen for a number of different reasons.
    /// Some are as follows.
    /// <list type="bullet">
    ///     <item>The handshake failed (any number of reasons).</item>
    ///     <item>The connection was idle for long enough.</item>
    ///     <item>The connection disconnected (lost contact with peer; no acknowledgments).</item>
    ///     <item>The connection encountered a protocol violation.</item>
    /// </list>
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_shutdown_initiated_by_transport"/>
    ShutdownInitiatedByTransport = 1,    // The transport started the shutdown process.

    /// <summary>
    /// This event is delivered when the peer application has terminated the application,
    /// with an application's protocol specific, 62-bit error code.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_shutdown_initiated_by_peer"/>
    ShutdownInitiatedByPeer = 2,

    /// <summary>
    /// This event is the last one delivered to the application,
    /// and indicates the connection may now be safely closed.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_shutdown_complete"/>
    ShutdownComplete = 3,

    /// <summary>
    /// This event is delivered when the local address used for the primary/active path communication has changed.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_local_address_changed"/>
    LocalAddressChanged = 4,

    /// <summary>
    /// This event is delivered when the remote address used for the primary/active path communication has changed.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_peer_address_changed"/>
    PeerAddressChanged = 5,

    /// <summary>
    /// This event is delivered when the peer has created a new stream.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_peer_stream_started"/>
    PeerStreamStarted = 6,

    /// <summary>
    /// This event indicates the peer is currently blocked on the number of parallel streams the app has configured it is willing to accept.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_streams_available"/>
    StreamsAvailable = 7,

    /// <summary>
    /// This event indicates the peer is currently blocked on the number of parallel streams the app has configured it is willing to accept.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_peer_needs_streams"/>
    PeerNeedsStreams = 8,

    /// <summary>
    /// This event indicates the processor or CPU that MsQuic has determined would be the best for processing the given connection.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_ideal_processor_changed"/>
    IdealProcessorChanged = 9,

    /// <summary>
    /// This event indicates the current state for sending unreliable datagrams has changed.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_datagram_state_changed"/>
    DatagramStateChanged = 10,

    /// <summary>
    /// This event indicates a received unreliable datagram from the peer.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_datagram_received"/>
    DatagramReceived = 11,

    /// <summary>
    /// This event indicates a state change for a previous unreliable datagram send via DatagramSend.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_datagram_send_state_changed"/>
    DatagramSendStateChanged = 12,

    /// <summary>
    /// This event indicates that a previous session has been successfully resumed at the TLS layer.
    /// This event is delivered for the server side only.
    /// The server app must indicate acceptance or rejection of the resumption ticket by returning a successful or failure status code from the event.
    /// If rejected by the server app, then resumption is rejected and a normal handshake will be performed.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_resumed"/>
    Resumed = 13,

    /// <summary>
    /// This event indicates to the client that a TLS resumption ticket has been received from the server.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_resumption_ticket_received"/>
    ResumptionTicketReceived = 14,

    /// <summary>
    /// This event indicates a certificate has been received from the peer.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#quic_connection_event_peer_certificate_received"/>
    PeerCertificateReceived = 15,
    ReliableResetNegotiated = 16,
    OneWayDelayNegotiated = 17,
    NetworkStatistics = 18
}