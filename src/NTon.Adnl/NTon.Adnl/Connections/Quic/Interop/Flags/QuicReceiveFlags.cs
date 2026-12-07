namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// A set of flags indicating describing the received data.
/// </summary>
[Flags]
public enum QuicReceiveFlags
{
    /// <summary>
    /// No special behavior.
    /// </summary>
    None = 0,

    /// <summary>
    /// The data was received in 0-RTT.
    /// </summary>
    Rtt0 = 1,

    /// <summary>
    /// FIN was included with this data.
    /// Used only for streamed data.
    /// </summary>
    Fin = 2
}