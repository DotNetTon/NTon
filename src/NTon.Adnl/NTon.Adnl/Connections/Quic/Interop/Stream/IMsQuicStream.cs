namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The layer at which application data is exchanged.
/// Streams may be opened by either peer of a connection and may be unidirectional or bidirectional.
/// For a single connection, as many streams as necessary may be created.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/API.html#stream"/>
public interface IMsQuicStream : IDisposable
{
    IMsQuicConnection Connection { get; }
    bool Incoming { get; }
    QuicStreamOpenFlags Flags { get; }
    ulong Id { get; }
    bool Started { get; }

    /// <inheritdoc cref="IMsQuicApi.StreamSend"/>
    ValueTask Send(
        ReadOnlyMemory<byte> data,
        QuicSendFlags flags = default,
        CancellationToken cancellationToken = default
    );
    ValueTask<ReadOnlyMemory<byte>> Receive(CancellationToken cancellationToken = default);

    /// <inheritdoc cref="IMsQuicApi.StreamShutdown"/>
    ValueTask Shutdown(
        QuicStreamShutdownFlags flags = QuicStreamShutdownFlags.Graceful,
        ulong errorCode = 0x0A,
        CancellationToken cancellationToken = default
    );
    ValueTask Abort();
}