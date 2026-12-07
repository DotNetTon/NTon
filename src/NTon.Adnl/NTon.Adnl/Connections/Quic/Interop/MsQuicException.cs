namespace NTon.Adnl.Connections.Quic.Interop;

public class MsQuicException(
    string message,
    QuicStatusCode statusCode = default,
    ulong? errorCode = null
) : Exception(message)
{
    public QuicStatusCode StatusCode { get; } = statusCode;
    public ulong? ErrorCode { get; } = errorCode;
    public MsQuicException(QuicStatus status) : this(status.ToString(), status.Code) { }
}