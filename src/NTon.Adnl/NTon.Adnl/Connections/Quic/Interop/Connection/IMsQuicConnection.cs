using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// Represents the actual QUIC connection state between the client and server.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/API.html#connection"/>
public interface IMsQuicConnection : IDisposable
{
    IMsQuicRegistration Registration { get; }
    bool Incoming { get; }
    IPEndPoint LocalEndPoint { get; }
    IPEndPoint RemoteEndPoint { get; }
    PublicKey PublicKey { get; }
    bool IsConnected { get; }

    /// <inheritdoc cref="QuicIdealProcessorChangedData.IdealProcessor"/>
    ushort IdealProcessor { get; }

    /// <inheritdoc cref="QuicStreamsAvailableData.BidirectionalCount"/>
    int BidirectionalStreamCount { get; }

    /// <inheritdoc cref="QuicStreamsAvailableData.UnidirectionalCount"/>
    int UnidirectionalStreamCount { get; }

    /// <inheritdoc cref="IMsQuicApi.StreamOpen"/>
    IMsQuicStream OpenStream(QuicStreamOpenFlags flags = default);

    ValueTask<IMsQuicStream> AcceptStream(CancellationToken cancellationToken = default);

    /// <inheritdoc cref="IMsQuicApi.ConnectionShutdown"/>
    ValueTask Shutdown(ulong errorCode = 0x0B, CancellationToken cancellationToken = default);
}