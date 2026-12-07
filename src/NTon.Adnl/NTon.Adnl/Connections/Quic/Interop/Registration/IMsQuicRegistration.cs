using System.Buffers;
using System.Net.Security;
using NTon.Logging;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// Manages the execution context for all child objects.
/// An app may open multiple registrations but ideally should only open one.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/API.html#registration"/>
public interface IMsQuicRegistration : IDisposable
{
    int DefaultBufferSize { get; set; }
    ArrayPool<byte> ArrayPool { get; set; }
    IMsQuicListener CreateListener(
        SslApplicationProtocol alpn,
        QuicSettings settings,
        ILoggerFactory? loggerFactory = null
    );
}