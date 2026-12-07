using System.Collections.Frozen;

namespace NTon.Adnl.Connections.Quic.Interop;

public enum QuicStatusCode
{
    Unknown = 0,

    /// <summary>
    /// The operation completed successfully.
    /// </summary>
    Success,

    /// <summary>
    /// The operation is pending.
    /// </summary>
    Pending,

    /// <summary>
    /// The operation will continue.
    /// </summary>
    Continue,

    /// <summary>
    /// Allocation of memory failed.
    /// </summary>
    OutOfMemory,

    /// <summary>
    /// An invalid parameter was encountered.
    /// </summary>
    InvalidParameter,

    /// <summary>
    /// The current state was not valid for this operation.
    /// </summary>
    InvalidState,

    /// <summary>
    /// The operation was not supported.
    /// </summary>
    NotSupported,

    /// <summary>
    /// The object was not found.
    /// </summary>
    NotFound,

    /// <summary>
    /// The buffer was too small for the operation.
    /// </summary>
    BufferTooSmall,

    /// <summary>
    /// The connection handshake failed.
    /// </summary>
    HandshakeFailure,

    /// <summary>
    /// The connection or stream was aborted.
    /// </summary>
    Aborted,

    /// <summary>
    /// The local address is already in use.
    /// </summary>
    AddressInUse,

    /// <summary>
    /// Binding to socket failed, likely caused by a family mismatch between local and remote address.
    /// </summary>
    InvalidAddress,

    /// <summary>
    /// The connection timed out waiting for a response from the peer.
    /// </summary>
    ConnectionTimeout,

    /// <summary>
    /// The connection timed out from inactivity.
    /// </summary>
    ConnectionIdle,

    /// <summary>
    /// An internal error was encountered.
    /// </summary>
    InternalError,

    /// <summary>
    /// The server is currently unreachable.
    /// </summary>
    Unreachable,

    /// <summary>
    /// The server refused the connection.
    /// </summary>
    ConnectionRefused,

    /// <summary>
    /// A protocol error was encountered.
    /// </summary>
    ProtocolError,

    /// <summary>
    /// A version negotiation error was encountered.
    /// </summary>
    VerNegError,

    TlsError,

    /// <summary>
    /// The peer app/user canceled the connection during the handshake.
    /// </summary>
    UserCanceled,

    /// <summary>
    /// The connection handshake failed to negotiate a common ALPN.
    /// </summary>
    AlpnNegFailure,
    StreamLimitReached,
    AlpnInUse,
    CloseNotify,
    BadCertificate,
    UnsupportedCertificate,
    RevokedCertificate,
    ExpiredCertificate,
    UnknownCertificate,
    RequiredCertificate,
    CertExpired,
    CertUntrustedRoot,
    CertNoCert,
    AddressNotAvailable
}
public static class QuicStatusCodeExtension
{
    private static readonly FrozenDictionary<int, QuicStatusCode> MapForCurrentOperatingSystem;
    private static readonly FrozenDictionary<QuicStatusCode, int> ReverseMapForCurrentOperatingSystem;
    static QuicStatusCodeExtension()
    {
        Dictionary<int, QuicStatusCode> map = OperatingSystem.IsWindows()
            ? Windows.Map
            : OperatingSystem.IsLinux() || OperatingSystem.IsAndroid()
                ? Linux.Map
                : OperatingSystem.IsMacOS() || OperatingSystem.IsIOS()
                    ? MacOS.Map
                    : new();

        MapForCurrentOperatingSystem = map.ToFrozenDictionary();
        ReverseMapForCurrentOperatingSystem = map
            .ToDictionary(kvp => kvp.Value, kvp => kvp.Key)
            .ToFrozenDictionary();
    }
    public static QuicStatusCode GetCodeOrDefault(int status, QuicStatusCode defaultValue = default)
        => MapForCurrentOperatingSystem.GetValueOrDefault(status, defaultValue);
    public static int ToStatus(this QuicStatusCode statusCode) => ReverseMapForCurrentOperatingSystem[statusCode];
    private static class Windows
    {
        internal static readonly Dictionary<int, QuicStatusCode> Map = new()
        {
            { 0, QuicStatusCode.Success }, // QUIC_STATUS_SUCCESS
            { -2, QuicStatusCode.Pending }, // QUIC_STATUS_PENDING
            { -1, QuicStatusCode.Continue }, // QUIC_STATUS_CONTINUE
            { unchecked((int)0x8007000E), QuicStatusCode.OutOfMemory },
            { unchecked((int)0x80070057), QuicStatusCode.InvalidParameter },
            { unchecked((int)0x8007001B), QuicStatusCode.InvalidState }, // ERROR_INVALID_STATE
            { unchecked((int)0x80004002), QuicStatusCode.NotSupported },
            { unchecked((int)0x80070490), QuicStatusCode.NotFound }, // ERROR_NOT_FOUND
            { unchecked((int)0x8007007A), QuicStatusCode.BufferTooSmall }, // ERROR_INSUFFICIENT_BUFFER
            { unchecked((int)0x80410000), QuicStatusCode.HandshakeFailure },
            { unchecked((int)0x80004004), QuicStatusCode.Aborted },
            { unchecked((int)0x80072740), QuicStatusCode.AddressInUse }, // WSAEADDRINUSE
            { unchecked((int)0x80072741), QuicStatusCode.InvalidAddress }, // WSAEADDRNOTAVAIL
            { unchecked((int)0x80410006), QuicStatusCode.ConnectionTimeout },
            { unchecked((int)0x80410005), QuicStatusCode.ConnectionIdle },
            { unchecked((int)0x800704D0), QuicStatusCode.Unreachable }, // ERROR_HOST_UNREACHABLE
            { unchecked((int)0x80410003), QuicStatusCode.InternalError },
            { unchecked((int)0x800704C9), QuicStatusCode.ConnectionRefused }, // ERROR_CONNECTION_REFUSED
            { unchecked((int)0x80410004), QuicStatusCode.ProtocolError },
            { unchecked((int)0x80410001), QuicStatusCode.VerNegError },
            { unchecked((int)0x80072B2C), QuicStatusCode.TlsError }, // WSA_SECURE_HOST_NOT_FOUND
            { unchecked((int)0x80410002), QuicStatusCode.UserCanceled },
            { unchecked((int)0x80410007), QuicStatusCode.AlpnNegFailure },
            { unchecked((int)0x80410008), QuicStatusCode.StreamLimitReached },
            { unchecked((int)0x80410009), QuicStatusCode.AlpnInUse },
            { unchecked((int)0x80410100), QuicStatusCode.CloseNotify },
            { unchecked((int)0x8041012A), QuicStatusCode.BadCertificate },
            { unchecked((int)0x8041012B), QuicStatusCode.UnsupportedCertificate },
            { unchecked((int)0x8041012C), QuicStatusCode.RevokedCertificate },
            { unchecked((int)0x8041012D), QuicStatusCode.ExpiredCertificate },
            { unchecked((int)0x8041012E), QuicStatusCode.UnknownCertificate },
            { unchecked((int)0x80410174), QuicStatusCode.RequiredCertificate },
            { unchecked((int)0x800B0101), QuicStatusCode.CertExpired },
            { unchecked((int)0x800B0109), QuicStatusCode.CertUntrustedRoot },
            { unchecked((int)0x8009030E), QuicStatusCode.CertNoCert },
            { unchecked((int)0x8007272F), QuicStatusCode.AddressNotAvailable }, // WSAEAFNOSUPPORT
        };
    }
    private static class Linux
    {
        internal static readonly Dictionary<int, QuicStatusCode> Map = new()
        {
            { 0, QuicStatusCode.Success }, // 0
            { -2, QuicStatusCode.Pending },
            { -1, QuicStatusCode.Continue },
            { 12, QuicStatusCode.OutOfMemory }, // ENOMEM
            { 22, QuicStatusCode.InvalidParameter }, // EINVAL
            { 1, QuicStatusCode.InvalidState }, // EPERM
            { 95, QuicStatusCode.NotSupported }, // EOPNOTSUPP
            { 2, QuicStatusCode.NotFound }, // ENOENT
            { 75, QuicStatusCode.BufferTooSmall }, // EOVERFLOW
            { 103, QuicStatusCode.HandshakeFailure }, // ECONNABORTED
            { 125, QuicStatusCode.Aborted }, // ECANCELED
            { 98, QuicStatusCode.AddressInUse }, // EADDRINUSE
            { 97, QuicStatusCode.InvalidAddress }, // EAFNOSUPPORT
            { 110, QuicStatusCode.ConnectionTimeout }, // ETIMEDOUT
            { 62, QuicStatusCode.ConnectionIdle }, // ETIME
            { 113, QuicStatusCode.Unreachable }, // EHOSTUNREACH
            { 5, QuicStatusCode.InternalError }, // EIO
            { 111, QuicStatusCode.ConnectionRefused }, // ECONNREFUSED
            { 71, QuicStatusCode.ProtocolError }, // EPROTO
            { 93, QuicStatusCode.VerNegError }, // EPROTONOSUPPORT
            { 126, QuicStatusCode.TlsError }, // ENOKEY
            { 130, QuicStatusCode.UserCanceled }, // EOWNERDEAD
            { 92, QuicStatusCode.AlpnNegFailure }, // ENOPROTOOPT
            { 86, QuicStatusCode.StreamLimitReached }, // ESTRPIPE
            { 91, QuicStatusCode.AlpnInUse }, // EPROTOTYPE
            { 200000256, QuicStatusCode.CloseNotify }, // QUIC_STATUS_TLS_ALERT(0)
            { 200000298, QuicStatusCode.BadCertificate }, // QUIC_STATUS_TLS_ALERT(42)
            { 200000299, QuicStatusCode.UnsupportedCertificate }, // QUIC_STATUS_TLS_ALERT(43)
            { 200000300, QuicStatusCode.RevokedCertificate }, // QUIC_STATUS_TLS_ALERT(44)
            { 200000301, QuicStatusCode.ExpiredCertificate }, // QUIC_STATUS_TLS_ALERT(45)
            { 200000302, QuicStatusCode.UnknownCertificate }, // QUIC_STATUS_TLS_ALERT(46)
            { 200000372, QuicStatusCode.RequiredCertificate }, // QUIC_STATUS_TLS_ALERT(116)
            { 200000513, QuicStatusCode.CertExpired }, // QUIC_STATUS_CERT_ERROR(1)
            { 200000514, QuicStatusCode.CertUntrustedRoot }, // QUIC_STATUS_CERT_ERROR(2)
            { 200000515, QuicStatusCode.CertNoCert }, // QUIC_STATUS_CERT_ERROR(3)
            { 99, QuicStatusCode.AddressNotAvailable }, // EADDRNOTAVAIL
        };
    }
    private static class MacOS
    {
        internal static readonly Dictionary<int, QuicStatusCode> Map = new()
        {
            { 0, QuicStatusCode.Success },
            { -2, QuicStatusCode.Pending },
            { -1, QuicStatusCode.Continue },
            { 12, QuicStatusCode.OutOfMemory }, // ENOMEM
            { 22, QuicStatusCode.InvalidParameter }, // EINVAL
            { 1, QuicStatusCode.InvalidState }, // EPERM
            { 102, QuicStatusCode.NotSupported }, // EOPNOTSUPP
            { 2, QuicStatusCode.NotFound }, // ENOENT
            { 84, QuicStatusCode.BufferTooSmall }, // EOVERFLOW
            { 53, QuicStatusCode.HandshakeFailure }, // ECONNABORTED
            { 89, QuicStatusCode.Aborted }, // ECANCELED
            { 48, QuicStatusCode.AddressInUse }, // EADDRINUSE
            { 47, QuicStatusCode.InvalidAddress }, // EAFNOSUPPORT
            { 60, QuicStatusCode.ConnectionTimeout }, // ETIMEDOUT
            { 101, QuicStatusCode.ConnectionIdle }, // ETIME
            { 65, QuicStatusCode.Unreachable }, // EHOSTUNREACH
            { 5, QuicStatusCode.InternalError }, // EIO
            { 61, QuicStatusCode.ConnectionRefused }, // ECONNREFUSED
            { 100, QuicStatusCode.ProtocolError }, // EPROTO
            { 43, QuicStatusCode.VerNegError }, // EPROTONOSUPPORT
            { 126, QuicStatusCode.TlsError }, // ENOKEY
            { 105, QuicStatusCode.UserCanceled }, // EOWNERDEAD
            { 42, QuicStatusCode.AlpnNegFailure }, // ENOPROTOOPT
            { 86, QuicStatusCode.StreamLimitReached }, // ESTRPIPE
            { 41, QuicStatusCode.AlpnInUse }, // EPROTOTYPE
            { 200000256, QuicStatusCode.CloseNotify },
            { 200000298, QuicStatusCode.BadCertificate },
            { 200000299, QuicStatusCode.UnsupportedCertificate },
            { 200000300, QuicStatusCode.RevokedCertificate },
            { 200000301, QuicStatusCode.ExpiredCertificate },
            { 200000302, QuicStatusCode.UnknownCertificate },
            { 200000372, QuicStatusCode.RequiredCertificate },
            { 200000513, QuicStatusCode.CertExpired },
            { 200000514, QuicStatusCode.CertUntrustedRoot },
            { 200000515, QuicStatusCode.CertNoCert },
            { 49, QuicStatusCode.AddressNotAvailable }, // EADDRNOTAVAIL
        };
    }
}