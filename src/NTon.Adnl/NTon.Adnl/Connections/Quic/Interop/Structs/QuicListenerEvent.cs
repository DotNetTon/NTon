using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html"/>
[StructLayout(LayoutKind.Sequential)]
public ref struct QuicListenerEvent
{
    /// <summary>
    /// The QUIC_LISTENER_EVENT_TYPE that indicates which type of event this is,
    /// and which payload to reference (if any) for additional information.
    /// </summary>
    public readonly QuicListenerEventType Type;

    /// <summary>
    /// The payload for QUIC listener events.
    /// </summary>
    public QuicListenerEventData Data;
}

[StructLayout(LayoutKind.Explicit)]
public ref struct QuicListenerEventData
{
    /// <inheritdoc cref="QuicNewConnection" path="/summary"/>
    [FieldOffset(0)]
    public QuicNewConnection NewConnection;

    /// <inheritdoc cref="QuicStopCompleteData" path="/summary"/>
    [FieldOffset(0)]
    public QuicStopCompleteData StopComplete;

    /// <inheritdoc cref="QuicDosModeChangedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicDosModeChangedData DosModeChanged;
}

/// <summary>
/// Details of the new connection are passed in the NEW_CONNECTION struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html#new_connection"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicNewConnection
{
    /// <summary>
    /// This field indicates the QUIC_NEW_CONNECTION_INFO structure for the new connection.
    /// </summary>
    public QuicNewConnectionInfo* Info { get; init; }

    /// <summary>
    /// This field indicates the valid handle to the new incoming connection.
    /// </summary>
    public QuicHandle* Connection { get; init; }
}

/// <summary>
/// Details of the listener stopping are indicated in STOP_COMPLETE struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html#stop_complete"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStopCompleteData
{
    /// <summary>
    /// This flag indicates the server has called <see cref="QuicApiTable.ListenerClose"/>.
    /// </summary>
    public bool AppCloseInProgress
    {
        get => (_flags & 1) != 0;
        init => _flags = (byte)(value ? _flags | 1 : _flags & ~1);
    }

    private readonly byte _flags;
}

/// <summary>
/// Details of the DoS mode change is indicated in the DOS_MODE_CHANGED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html#dos_mode_changed"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicDosModeChangedData
{
    /// <summary>
    /// If TRUE, DoS mode is currently enabled on the listener object,
    /// else DoS mode is currently disabled on the listener object.
    /// </summary>
    public bool DosModeEnabled
    {
        get => (_flags & 1) != 0;
        init => _flags = (byte)(value ? _flags | 1 : _flags & ~1);
    }

    private readonly byte _flags;
}