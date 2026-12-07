using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using NTon.Logging;

namespace NTon.Adnl.Connections.Quic.Interop;

internal class MsQuicStream : MsQuicComponent, IMsQuicStream
{
    public IMsQuicConnection Connection => _connection;
    public bool Incoming { get; }
    public QuicStreamOpenFlags Flags { get; }
    public ulong Id { get; private set; }
    public bool Started { get; private set; }

    private readonly ILogger? _logger;
    private readonly MsQuicConnection _connection;
    private readonly ArrayPool<byte> _arrayPool;
    private readonly ValueTaskSource _completedVts = new();
    private readonly ValueTaskSource _sentVts = new();
    private readonly ValueTaskSource _shutdownVts = new();
    private byte[] _receiveBuffer;
    private MsQuicBuffers _sendBuffers;
    private int _bytesReceived;
    private bool _isDisposed;
    public unsafe MsQuicStream(
        MsQuicConnection connection,
        QuicStreamOpenFlags flags = default,
        ILoggerFactory? loggerFactory = null
    ) : this(connection, loggerFactory)
    {
        Incoming = false;
        Flags = flags;
        Api.StreamOpen(connection, flags, &NativeCallback, Context, out QuicHandle* quicHandle).ThrowIfFail();
        Handle = quicHandle;

#if DEBUG
        _logger?.Trace($"Outgoing stream started with flags {flags}.");
#endif
    }
    public unsafe MsQuicStream(
        MsQuicConnection connection,
        QuicPeerStreamStartedData streamData,
        ILoggerFactory? loggerFactory = null
    ) : this(connection, loggerFactory)
    {
        Incoming = true;
        Flags = streamData.Flags;
        Handle = streamData.Stream;
        Api.SetCallbackHandler(
            this,
            (delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicStreamEvent*, int>)&NativeCallback,
            Context
        );

#if DEBUG
        _logger?.Trace($"Incoming stream started with flags {streamData.Flags}.");
#endif
    }
    private MsQuicStream(MsQuicConnection connection, ILoggerFactory? loggerFactory = null) : base(connection.Api)
    {
        _logger = loggerFactory?.CreateLogger($"{nameof(MsQuicStream)}");
        _connection = connection;
        _arrayPool = connection.Registration.ArrayPool;
        _receiveBuffer = _arrayPool.Rent(connection.Registration.DefaultBufferSize);
    }
    public unsafe ValueTask Send(
        ReadOnlyMemory<byte> data,
        QuicSendFlags flags = default,
        CancellationToken cancellationToken = default
    )
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_sentVts.TryInitialize(out ValueTask valueTask, cancellationToken))
        {
            _sendBuffers.Initialize(data);

            QuicStatus status = Api.StreamSend(this, _sendBuffers.Buffers, (uint)_sendBuffers.Count, flags);

            if (status.IsFail)
            {
                _sendBuffers.Reset();

                throw new MsQuicException($"Failed to send data. Status code is '{status.Code}'.", status.Code);
            }

#if DEBUG
            _logger?.Trace($"Sent {data.Length} bytes.");
#endif
        }

        return valueTask;
    }
    public async ValueTask<ReadOnlyMemory<byte>> Receive(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        _completedVts.TryInitialize(out ValueTask valueTask, cancellationToken);

        await valueTask.ConfigureAwait(false);

        return _receiveBuffer.AsMemory(0, _bytesReceived);
    }
    public ValueTask Shutdown(
        QuicStreamShutdownFlags flags = QuicStreamShutdownFlags.Graceful,
        ulong errorCode = 0x0A,
        CancellationToken cancellationToken = default
    )
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (!Started)
            return ValueTask.CompletedTask;

        if (_shutdownVts.TryInitialize(out ValueTask valueTask, cancellationToken))
            Api.StreamShutdown(this, flags, errorCode).ThrowIfFail();

        return valueTask;
    }
    public ValueTask Abort()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        // If the application needs to quickly discard all stream state and doesn't care about the result,
        // it should first call StreamShutdown with the QUIC_STREAM_SHUTDOWN_FLAG_ABORT and QUIC_STREAM_SHUTDOWN_FLAG_IMMEDIATE flags,
        // specifying an appropriate error code.
        // Then, only after the QUIC_STREAM_EVENT_SHUTDOWN_COMPLETE should the app call close. This event will happen immediately.
        const QuicStreamShutdownFlags flags = QuicStreamShutdownFlags.Abort | QuicStreamShutdownFlags.Immediate;

        _shutdownVts.TryInitialize(out ValueTask valueTask);

        if (!_shutdownVts.IsCompleted)
            Api.StreamShutdown(this, flags, 0x0A).ThrowIfFail();

        return valueTask;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe int NativeCallback(QuicHandle* _, void* context, QuicStreamEvent* @event)
    {
        GCHandle stateHandle = GCHandle.FromIntPtr((nint)context);

        if (stateHandle is { IsAllocated: true, Target: MsQuicStream instance })
            return instance.HandleEvent(@event->Type, ref @event->Data).ToStatus();

        Console.WriteLine($"{nameof(MsQuicStream)}.NativeCallback. InvalidState. Event: {@event->Type}");

        return QuicStatusCode.InvalidState.ToStatus();
    }
    internal QuicStatusCode HandleEvent(QuicStreamEventType type, ref QuicStreamEventData data)
    {
#if DEBUG
        _logger?.Trace($"{GetHashCode()}. Stream event: {type}");
#endif

        try
        {
            return type switch
            {
                QuicStreamEventType.StartComplete => OnStartComplete(ref data.StartComplete),
                QuicStreamEventType.Receive => OnReceive(ref data.Receive),
                QuicStreamEventType.SendComplete => OnSendComplete(ref data.SendComplete),
                QuicStreamEventType.PeerSendShutdown => OnPeerSendShutdown(), // event without payload
                QuicStreamEventType.PeerSendAborted => OnPeerSendAborted(ref data.PeerSendAborted),
                QuicStreamEventType.PeerReceiveAborted => OnPeerReceiveAborted(ref data.PeerReceiveAborted),
                QuicStreamEventType.SendShutdownComplete => OnSendShutdownComplete(ref data.SendShutdownComplete),
                QuicStreamEventType.ShutdownComplete => OnShutdownComplete(ref data.ShutdownComplete),
                QuicStreamEventType.IdealSendBufferSize => QuicStatusCode.Success,
                QuicStreamEventType.PeerAccepted => OnPeerAccepted(),
                QuicStreamEventType.CancelOnLoss => QuicStatusCode.Success,
                QuicStreamEventType.ReceiveBufferNeeded => QuicStatusCode.Success,
                _ => throw new NotSupportedException()
            };
        }
        catch (Exception e)
        {
            _logger?.Error($"{nameof(HandleEvent)}|{type}", e);

            return QuicStatusCode.InternalError;
        }
    }
    private QuicStatusCode OnStartComplete(ref QuicStreamStartCompleteData data)
    {
        QuicStatus status = data.Status;

        if (status.IsSuccess)
        {
            Id = data.Id;

            if (data.PeerAccepted)
                Started = true;

            // If PeerAccepted == 0, we will later receive PEER_ACCEPTED event, which will complete the _startedTcs.
        }
        else
        {
            _completedVts.TrySetException(new MsQuicException(
                $"Stream startup was failed. Status code is '{status.Code}'",
                status.Code
            ));
        }

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnReceive(ref QuicStreamReceiveData data)
    {
#if DEBUG
        _logger?.Trace($"AbsoluteOffset: {data.AbsoluteOffset}");
        _logger?.Trace($"TotalBufferLength: {data.TotalBufferLength}");
        _logger?.Trace($"BufferCount: {data.BufferCount}");
        _logger?.Trace($"Flags: {data.Flags}");
#endif

        int totalBufferLength = (int)data.TotalBufferLength;
        int absoluteOffset = (int)data.AbsoluteOffset;
        int bufferSizeNeeded = totalBufferLength + absoluteOffset;

        if (bufferSizeNeeded > _receiveBuffer.Length)
        {
            byte[] oldBuffer = _receiveBuffer;
            int newBufferSize = oldBuffer.Length + _connection.Registration.DefaultBufferSize;

            _receiveBuffer = _arrayPool.Rent(Math.Max(bufferSizeNeeded, newBufferSize));
            oldBuffer.CopyTo(_receiveBuffer);
            _arrayPool.Return(oldBuffer);

            _logger?.Warn($"Receive buffer size increased to {_receiveBuffer.Length} bytes.");
        }

        Span<byte> bufferSlice = _receiveBuffer.AsSpan(absoluteOffset);
        ReadOnlySpan<QuicBuffer> receivedBuffers = data.GetBuffersSpan();

        for (int i = 0, count = receivedBuffers.Length; i < count; i++)
        {
            Span<byte> receivedBuffer = receivedBuffers[i].Span;

            receivedBuffer.CopyTo(bufferSlice);
            bufferSlice = bufferSlice[receivedBuffer.Length..];
        }

        _bytesReceived += totalBufferLength;

        return QuicStatusCode.Success;
    }
    private unsafe QuicStatusCode OnSendComplete(ref QuicStreamSendCompleteData data)
    {
        _sendBuffers.Reset();

        if (data.IsCanceled)
            _sentVts.TrySetCanceled();
        else
            _sentVts.TrySetResult();

#if DEBUG
        _logger?.Trace($"IsCanceled: {data.IsCanceled}, ClientContext: {(nint)data.ClientContext}");
#endif

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnPeerSendShutdown()
    {
        _completedVts.TrySetResult();

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnPeerSendAborted(ref QuicStreamPeerAbortedData data)
    {
        _completedVts.TrySetException(new MsQuicException(
            $"PeerSendAborted. ErrorCode: {data.ErrorCode}.",
            QuicStatusCode.Aborted
        ));

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnPeerReceiveAborted(ref QuicStreamPeerAbortedData data)
    {
        _sentVts.TrySetException(new MsQuicException(
            $"PeerReceiveAborted. ErrorCode: {data.ErrorCode}.",
            QuicStatusCode.Aborted
        ));

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnSendShutdownComplete(ref QuicStreamSendShutdownCompleteData data)
    {
        _sentVts.TrySetResult();

#if DEBUG
        _logger?.Trace($"IsGraceful: {data.IsGraceful}");
#endif

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnShutdownComplete(ref QuicStreamShutdownCompleteData data)
    {
#if DEBUG
        _logger?.Trace(
            $"Flags: {data.ConnectionShutdown} {data.ConnectionShutdownByApp} {data.ConnectionClosedRemotely}, " +
            $"ErrorCode: {data.ConnectionErrorCode}, CloseStatus: {data.ConnectionCloseStatus}"
        );
#endif

        if (data.ConnectionShutdown && !data.ConnectionShutdownByApp)
        {
            QuicStatus status = data.ConnectionCloseStatus;
            MsQuicException exception = new MsQuicException(
                $"The stream was shut down by {(data.ConnectionClosedRemotely ? "peer" : "transport")}. " +
                $"Status code is '{status.Code}'. " +
                $"Error code is '{data.ConnectionErrorCode}'.",
                status.Code,
                data.ConnectionErrorCode
            );

            _sentVts.TrySetException(exception);
            _completedVts.TrySetException(exception);
        }
        else
        {
            _sentVts.TrySetCanceled();
            _completedVts.TrySetCanceled();
        }

        _shutdownVts.TrySetResult();

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnPeerAccepted()
    {
        Started = true;

        return QuicStatusCode.Success;
    }
    protected override void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        Api.StreamClose(this);
        _completedVts.TrySetCanceled();
        _sentVts.TrySetCanceled();
        _shutdownVts.TrySetCanceled();
        _arrayPool.Return(_receiveBuffer);
        _sendBuffers.Dispose();

        base.Dispose(disposing);
    }
}