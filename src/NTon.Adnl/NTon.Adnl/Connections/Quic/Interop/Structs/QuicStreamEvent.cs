using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_LISTENER_EVENT.html"/>
[StructLayout(LayoutKind.Sequential)]
public ref struct QuicStreamEvent
{
    /// <summary>
    /// The QUIC_STREAM_EVENT_TYPE that indicates which type of event this is,
    /// and which payload to reference (if any) for additional information.
    /// </summary>
    public readonly QuicStreamEventType Type;

    /// <summary>
    /// The payload for QUIC stream events.
    /// </summary>
    public QuicStreamEventData Data;
}

[StructLayout(LayoutKind.Explicit)]
public ref struct QuicStreamEventData
{
    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamStartCompleteData StartComplete;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamReceiveData Receive;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamSendCompleteData SendComplete;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamPeerAbortedData PeerSendAborted;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamPeerAbortedData PeerReceiveAborted;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamSendShutdownCompleteData SendShutdownComplete;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamShutdownCompleteData ShutdownComplete;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamIdealSendBufferSizeData IdealSendBufferSize;

    /// <inheritdoc cref="QuicStreamStartCompleteData"/>
    [FieldOffset(0)]
    public QuicStreamCancelOnLossData CancelOnLoss;
}

/// <summary>
/// Additional state from the <see cref="QuicApiTable.StreamStart"/> operation is included in this payload struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#start_complete"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStreamStartCompleteData
{
    /// <summary>
    /// If TRUE, the peer has accepted the stream.
    /// </summary>
    public bool PeerAccepted
    {
        get => (_flags & 1) != 0;
        init => _flags = (byte)(value ? _flags | 1 : _flags & ~1);
    }

    /// <summary>
    /// <see cref="QuicStatus"/> value to indicate the operation completion code.
    /// </summary>
    public int Status { get; init; }

    /// <summary>
    /// Stream ID if available.
    /// </summary>
    public ulong Id { get; init; }

    private readonly byte _flags;
}

/// <summary>
/// Received data on the stream is passed in this struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#receive"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicStreamReceiveData
{
    /// <summary>
    /// Absolute offset of the current data payload from the start of the receive operation.
    /// </summary>
    public ulong AbsoluteOffset { get; init; }

    /// <summary>
    /// MsQuic indicates the total buffer length of the data in this parameter.
    /// Receiving data goes beyond handling of this stream event callback.
    /// See <see href="https://microsoft.github.io/msquic/msquicdocs/docs/Streams.html#Receiving">Receiving Data On Streams</see>
    /// for the various different approaches to receiving data on a stream.
    /// Upon successful handling of this event,
    /// the event handler should return one of <see cref="QuicStatusCode.Success"/> or <see cref="QuicStatusCode.Continue"/> or
    /// <see cref="QuicStatusCode.Pending"/> to the MsQuic library,
    /// depending on the chosen approach to handling the received data.
    /// </summary>
    public ulong TotalBufferLength { get; init; }

    /// <summary>
    /// An array of QUIC_BUFFERs containing received data.
    /// The lifetime of the Buffers array itself is limited to the scope of the callback:
    /// if the received data is handled asynchronously (<see cref="QuicStatusCode.Pending"/>), the QUIC_BUFFER array must be copied.
    /// </summary>
    public QuicBuffer* Buffers { get; init; }

    /// <summary>
    /// Count of QUIC_BUFFERs in this payload.
    /// </summary>
    public uint BufferCount { get; init; }

    /// <inheritdoc cref="QuicReceiveFlags" path="/summary"/>
    public QuicReceiveFlags Flags { get; init; }
    public ReadOnlySpan<QuicBuffer> GetBuffersSpan() => new(Buffers, (int)BufferCount);
}

/// <summary>
/// Data for <see cref="QuicApiTable.StreamSend"/> completion is included in this struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#send_complete"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicStreamSendCompleteData
{
    /// <inheritdoc cref="Canceled"/>
    public bool IsCanceled => Canceled != 0;

    /// <summary>
    /// Indicates that the <see cref="QuicApiTable.StreamSend"/> operation was canceled.
    /// </summary>
    public byte Canceled { get; init; }

    /// <summary>
    /// Client context to match this event with the original <see cref="QuicApiTable.StreamSend"/> operation.
    /// </summary>
    public void* ClientContext { get; init; }
}

/// <summary>
/// Additional details of the send/receive abort event are passed in this struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#send_aborted"/>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#receive_aborted"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStreamPeerAbortedData
{
    /// <summary>
    /// Application's protocol specific, 62-bit error code.
    /// </summary>
    public ulong ErrorCode { get; init; }
}

/// <summary>
/// Additional details of send shutdown completion are passed in this struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#send_shutdown_complete"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStreamSendShutdownCompleteData
{
    public bool IsGraceful => Graceful != 0;
    public byte Graceful { get; init; }
}

/// <summary>
/// Additional details for the stream shutdown are passed in this struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#shutdown_complete"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStreamShutdownCompleteData
{
    /// <summary>
    /// If TRUE, the Connection corresponding to this stream has been closed locally or remotely.
    /// </summary>
    public bool ConnectionShutdown
    {
        get => (_flags & 1) != 0;
        init => _flags = (byte)(value ? _flags | 1 : _flags & ~1);
    }

    /// <summary>
    /// If TRUE, the application is in the process of closing the stream.
    /// </summary>
    public bool AppCloseInProgress
    {
        get => (_flags & 2) != 0;
        init => _flags = (byte)(value ? _flags | 2 : _flags & ~2);
    }

    /// <summary>
    /// If TRUE, the application shutdown the Connection corresponding to this stream.
    /// </summary>
    public bool ConnectionShutdownByApp
    {
        get => (_flags & 4) != 0;
        init => _flags = (byte)(value ? _flags | 4 : _flags & ~4);
    }

    /// <summary>
    /// If TRUE, the Connection corresponding to this stream has been closed remotely.
    /// </summary>
    public bool ConnectionClosedRemotely
    {
        get => (_flags & 8) != 0;
        init => _flags = (byte)(value ? _flags | 8 : _flags & ~8);
    }

    private readonly byte _flags;

    /// <summary>
    /// 62-bit Connection closure error code, if any.
    /// </summary>
    public ulong ConnectionErrorCode { get; init; }

    /// <summary>
    /// <see cref="QuicStatus"/> value of the connection close operation, if any.
    /// </summary>
    public int ConnectionCloseStatus { get; init; }
}

/// <summary>
/// Ideal send buffer size is indicated in this struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#ideal_send_buffer_size"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStreamIdealSendBufferSizeData
{
    /// <summary>
    /// Ideal send buffer size in bytes for each <see cref="QuicApiTable.StreamSend"/> operation to avoid idling the connection.
    /// </summary>
    public ulong ByteCount { get; init; }
}

/// <summary>
/// Ideal send buffer size is indicated in this struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_STREAM_EVENT.html#cancel_on_loss"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStreamCancelOnLossData
{
    /// <summary>
    /// The application can set this 62 bit error code to communicate to the peer about the stream shutdown,
    /// which is received by the peer as a <see cref="QuicStreamEventType.PeerSendAborted"/> event on its stream object.
    /// </summary>
    public ulong ErrorCode { get; init; }
}