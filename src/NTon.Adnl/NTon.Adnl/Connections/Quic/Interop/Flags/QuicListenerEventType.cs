namespace NTon.Adnl.Connections.Quic.Interop;

public enum QuicListenerEventType
{
    /// <summary>
    /// This event is delivered when a new connection is received by the listener.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html#quic_listener_event_new_connection"/>
    NewConnection = 0,

    /// <summary>
    /// This event is delivered when server app wants to stop receiving new incoming connections.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html#quic_listener_event_stop_complete"/>
    StopComplete = 1,

    /// <summary>
    /// This event indicates an automated change in the DoS mode on the listener object in the MsQuic library.
    /// This event is delivered only for listener objects that have opted in for DoS mode change events.
    /// Refer to the <see href="https://microsoft.github.io/msquic/msquicdocs/docs/Settings.html#Listener_Parameters">Listener Parameters</see> documentation for further information.
    /// </summary>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html#quic_listener_event_dos_mode_changed"/>
    DosModeChanged = 2
}