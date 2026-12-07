using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Connections.Quic.Interop;

namespace NTon.Adnl.Tests.Quic;

public class MsQuicStreamTest : MsQuicBaseTest
{
    private readonly MsQuicConnection _connection;
    private readonly MsQuicStream _stream;
    public MsQuicStreamTest()
    {
        QuicStreamOpenFlags flags = QuicStreamOpenFlags.AppOwnedBuffers;

        _connection = CreateConnection();

        Assert.Equal(ArrayPool.PoolSize, ArrayPool.AvailableCount);

        _stream = new MsQuicStream(_connection, flags);

        Assert.False(_stream.Incoming);
        Assert.Equal(0UL, _stream.Id);
        Assert.False(_stream.Started);
        Assert.Equal(ArrayPool.PoolSize - 1, ArrayPool.AvailableCount);
        Api.Verify(x => x.StreamOpen(
            _connection,
            flags,
            It.IsAny<nint>(),
            It.IsAny<GCHandle>(),
            out It.Ref<nint>.IsAny
        ));
        Api.VerifyNoOtherCalls();
        Api.Invocations.Clear();
    }

    [Fact]
    public unsafe void Outgoing()
    {
        int arrayPoolSize = ArrayPool.AvailableCount;

        QuicHandle quicHandle = new();
        QuicHandle* ptr = &quicHandle;
        QuicPeerStreamStartedData streamData = new() { Stream = ptr };
        MsQuicStream stream = new(_connection, streamData);

        Assert.True(stream.Incoming);
        Assert.Equal(0UL, stream.Id);
        Assert.False(stream.Started);
        Assert.Equal((nint)ptr, (nint)stream.Handle);
        Assert.Equal(arrayPoolSize - 1, ArrayPool.AvailableCount);

        stream.Dispose();

        Assert.Equal(arrayPoolSize, ArrayPool.AvailableCount);
        Api.Verify(x => x.SetCallbackHandler(
            stream,
            It.IsAny<nint>(),
            It.IsAny<GCHandle>()
        ));
        Api.Verify(x => x.StreamClose(stream));
    }

    [Fact]
    public async Task StartFailedOnComplete()
    {
        QuicStreamEventData data = new ()
        {
            StartComplete = new()
            {
                PeerAccepted = false,
                Status = QuicStatusCode.Aborted.ToStatus(),
            }
        };

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.StartComplete, ref data));
        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(
            async () => await _stream.Receive(TestContext.Current.CancellationToken)
        );
        Assert.Equal(QuicStatusCode.Aborted, ex.StatusCode);
        Assert.False(_stream.Started);
    }

    [Fact]
    public void StartPeerAccepted()
    {
        const ulong id = 1234567890;
        QuicStreamEventData data1 = new()
        {
            StartComplete = new()
            {
                PeerAccepted = false,
                Status = QuicStatusCode.Success.ToStatus(),
                Id = id
            }
        };
        QuicStreamEventData data2 = new();

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.StartComplete, ref data1));
        Assert.Equal(id, _stream.Id);
        Assert.False(_stream.Started);

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.PeerAccepted, ref data2));
        Assert.Equal(id, _stream.Id);
        Assert.True(_stream.Started);
    }

    [Fact]
    public async Task Send()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(32);
        QuicSendFlags flags = QuicSendFlags.Fin;
        QuicStreamEventData data = new() { SendComplete = new() };

        Task sendTask = _stream.Send(bytes, flags, TestContext.Current.CancellationToken).AsTask();

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.SendComplete, ref data));
        await sendTask;

        Api.Verify(x => x.StreamSend(
            _stream,
            It.IsAny<nint>(),
            1,
            flags,
            It.IsAny<nint>()
        ));
    }

    [Fact]
    public async Task SendFailed()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(32);
        QuicSendFlags flags = QuicSendFlags.Fin;
        QuicStatusCode statusCode = QuicStatusCode.Aborted;

        Api.Setup(x => x.StreamSend(
            It.IsAny<MsQuicStream>(),
            It.IsAny<nint>(),
            It.IsAny<uint>(),
            It.IsAny<QuicSendFlags>(),
            It.IsAny<nint>()
        )).Returns(new QuicStatus(statusCode));

        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(
            () => _stream.Send(bytes, flags, TestContext.Current.CancellationToken).AsTask()
        );
        Assert.Equal(statusCode, ex.StatusCode);
        Api.Verify(x => x.StreamSend(
            _stream,
            It.IsAny<nint>(),
            1,
            flags,
            It.IsAny<nint>()
        ));
    }

    [Fact]
    public async Task SendAbortedOnPeerReceiveAborted()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(32);
        QuicSendFlags flags = QuicSendFlags.Fin;
        QuicStreamEventData data = new()
        {
            PeerReceiveAborted = new() { ErrorCode = 123 }
        };

        Task sendTask = _stream.Send(bytes, flags, TestContext.Current.CancellationToken).AsTask();

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.PeerReceiveAborted, ref data));
        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(() => sendTask);
        Assert.Equal(QuicStatusCode.Aborted, ex.StatusCode);
        Api.Verify(x => x.StreamSend(
            _stream,
            It.IsAny<nint>(),
            1,
            flags,
            It.IsAny<nint>()
        ));
    }

    [Fact]
    public async Task SendAbortedOnShutdown()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(32);
        QuicSendFlags flags = QuicSendFlags.Fin;
        QuicStatus status = new(QuicStatusCode.InternalError);
        QuicStreamEventData data = new()
        {
            ShutdownComplete = new()
            {
                ConnectionShutdown = true,
                ConnectionShutdownByApp = false,
                ConnectionCloseStatus = status.Status
            }
        };

        Task sendTask = _stream.Send(bytes, flags, TestContext.Current.CancellationToken).AsTask();

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.ShutdownComplete, ref data));
        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(() => sendTask);
        Assert.Equal(status.Code, ex.StatusCode);
        Api.Verify(x => x.StreamSend(
            _stream,
            It.IsAny<nint>(),
            1,
            flags,
            It.IsAny<nint>()
        ));
    }

    [Fact]
    public async Task Receive()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(32);
        Task<ReadOnlyMemory<byte>> receiveTask = _stream.Receive(TestContext.Current.CancellationToken).AsTask();

        ReceiveBuffers([bytes.AsMemory(24, 8)], 24, QuicReceiveFlags.Fin);
        ReceiveBuffers([bytes.AsMemory(16, 8)], 16);
        ReceiveBuffers([bytes.AsMemory(0, 8), bytes.AsMemory(8, 8)], 0);

        Assert.False(receiveTask.IsCompleted);

        QuicStreamEventData data = new();
        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.PeerSendShutdown, ref data));

        ReadOnlyMemory<byte> result = await receiveTask;
        Assert.True(bytes.SequenceEqual(result.Span));
    }

    [Fact]
    public async Task ReceiveBufferOverflow()
    {
        int partSize = Registration.DefaultBufferSize;
        byte[] bytes = RandomNumberGenerator.GetBytes(partSize * 3);
        Task<ReadOnlyMemory<byte>> receiveTask = _stream.Receive(TestContext.Current.CancellationToken).AsTask();

        ReceiveBuffers([bytes.AsMemory(0, partSize)], 0);
        ReceiveBuffers([bytes.AsMemory(partSize)], (ulong)partSize, QuicReceiveFlags.Fin);

        Assert.False(receiveTask.IsCompleted);

        QuicStreamEventData data = new();
        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.PeerSendShutdown, ref data));

        ReadOnlyMemory<byte> result = await receiveTask;
        Assert.True(bytes.SequenceEqual(result.Span));
    }

    [Fact]
    public async Task ReceiveCancelByToken()
    {
        CancellationTokenSource cts = new();

        Task receiveTask = _stream.Receive(cts.Token).AsTask();

        await cts.CancelAsync();
        OperationCanceledException ex = await Assert.ThrowsAsync<OperationCanceledException>(() => receiveTask);

        Assert.Equal(cts.Token, ex.CancellationToken);
    }

    [Fact]
    public async Task ReceiveAbortedOnPeerSendAborted()
    {
        QuicStreamEventData data = new()
        {
            PeerSendAborted = new() { ErrorCode = 123 }
        };

        Task receiveTask = _stream.Receive(TestContext.Current.CancellationToken).AsTask();

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.PeerSendAborted, ref data));
        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(() => receiveTask);
        Assert.Equal(QuicStatusCode.Aborted, ex.StatusCode);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task ReceiveCancelOnShutdown(bool connectionShutdown, bool connectionShutdownByApp)
    {
        QuicStreamEventData data = new()
        {
            ShutdownComplete = new()
            {
                ConnectionShutdown = connectionShutdown,
                ConnectionShutdownByApp = connectionShutdownByApp
            }
        };

        Task receiveTask = _stream.Receive(TestContext.Current.CancellationToken).AsTask();

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.ShutdownComplete, ref data));
        OperationCanceledException ex = await Assert.ThrowsAsync<OperationCanceledException>(() => receiveTask);

        Assert.Equal(CancellationToken.None, ex.CancellationToken);
    }

    [Fact]
    public async Task ReceiveAbortedOnShutdown()
    {
        QuicStatus status = new(QuicStatusCode.InternalError);
        QuicStreamEventData data = new()
        {
            ShutdownComplete = new()
            {
                ConnectionShutdown = true,
                ConnectionShutdownByApp = false,
                ConnectionCloseStatus = status.Status
            }
        };

        Task receiveTask = _stream.Receive(TestContext.Current.CancellationToken).AsTask();

        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.ShutdownComplete, ref data));
        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(() => receiveTask);
        Assert.Equal(status.Code, ex.StatusCode);
    }

    [Fact]
    public async Task Shutdown()
    {
        StartPeerAccepted();

        const QuicStreamShutdownFlags flags = QuicStreamShutdownFlags.Graceful;
        const ulong errorCode = 0x0A;
        QuicStreamEventData data = new() { ShutdownComplete = new() };
        Task shutdownTask = _stream.Shutdown(cancellationToken: TestContext.Current.CancellationToken).AsTask();

        Assert.False(shutdownTask.IsCompleted);
        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.ShutdownComplete, ref data));

        await shutdownTask;
        Api.Verify(x => x.StreamShutdown(_stream, flags, errorCode));
    }

    /// <summary>
    /// If a stream isn't started, it will not be shutdown (skip "StreamShutdown" invoke)
    /// </summary>
    [Fact]
    public async Task ShutdownNotStartedStream()
    {
        await _stream.Shutdown(cancellationToken: TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Abort()
    {
        const QuicStreamShutdownFlags flags = QuicStreamShutdownFlags.Abort | QuicStreamShutdownFlags.Immediate;
        QuicStreamEventData data = new() { ShutdownComplete = new() };
        Task abortTask = _stream.Abort().AsTask();

        Assert.False(abortTask.IsCompleted);
        Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.ShutdownComplete, ref data));

        await abortTask;
        Api.Verify(x => x.StreamShutdown(_stream, flags, 0x0A));
    }

    /// <summary>
    /// If a stream shutdown already, it will not be aborted (skip "StreamShutdown" invoke)
    /// </summary>
    [Fact]
    public async Task AbortOnShutdownAlready()
    {
        await Shutdown();
        await _stream.Abort();
    }

    [Fact]
    public void DisposeStream()
    {
        _stream.Dispose();
        Api.Verify(x => x.StreamClose(_stream));
    }
    private unsafe void ReceiveBuffers(
        ReadOnlySpan<ReadOnlyMemory<byte>> buffers,
        ulong absoluteOffset,
        QuicReceiveFlags flags = default
    )
    {
        QuicBuffer[] quicBuffers = new QuicBuffer[buffers.Length];
        ulong totalBufferLength = 0;

        for (int i = 0; i < quicBuffers.Length; i++)
        {
            ReadOnlyMemory<byte> buffer = buffers[i];
            totalBufferLength += (ulong)buffer.Length;

            fixed (byte* bufferPtr = buffer.Span)
            {
                quicBuffers[i] = new QuicBuffer
                {
                    Length = (uint)buffer.Length,
                    Buffer = bufferPtr
                };
            }
        }

        fixed (QuicBuffer* buffersPtr = quicBuffers)
        {
            QuicStreamEventData data = new()
            {
                Receive = new()
                {
                    AbsoluteOffset = absoluteOffset,
                    TotalBufferLength = totalBufferLength,
                    Buffers = buffersPtr,
                    BufferCount = (uint)buffers.Length,
                    Flags = flags
                }
            };

            Assert.Equal(QuicStatusCode.Success, _stream.HandleEvent(QuicStreamEventType.Receive, ref data));
        }
    }
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _stream.Dispose();
        _connection.Dispose();
        Assert.Equal(ArrayPool.PoolSize, ArrayPool.AvailableCount);
    }
}