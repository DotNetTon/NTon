namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// A set of flags that control the behavior of <see cref="QuicApiTable.StreamOpen"/>.
/// </summary>
[Flags]
public enum QuicStreamOpenFlags
{
    /// <summary>
    /// No special behavior. Defaults to bidirectional stream.
    /// </summary>
    None = 0x0000,

    /// <summary>
    /// Opens a unidirectional stream.
    /// </summary>
    Unidirectional = 0x0001,

    /// <summary>
    /// Indicates that the stream may be sent in 0-RTT.
    /// </summary>
    ZeroRtt = 0x0002,

    /// <summary>
    /// Indicates stream ID flow control limit updates for the connection should be delayed to <see cref="QuicApiTable.StreamClose"/>.
    /// </summary>
    DelayIdFcUpdates = 0x0004,

    /// <summary>
    /// Receive buffers are owned by the app and will be provided using StreamProvideReceiveBuffers.
    /// MsQuic won't allocate any buffers for the stream.
    /// </summary>
    AppOwnedBuffers = 0x0008
}