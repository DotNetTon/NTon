namespace NTon.Adnl.Connections.Quic.Interop;

public enum QuicTlsAlertCodes
{
    Success = 0xFFFF,
    UnexpectedMessage = 10,
    BadCertificate = 42,
    UnsupportedCertificate = 43,
    CertificateRevoked = 44,
    CertificateExpired = 45,
    CertificateUnknown = 46,
    IllegalParameter = 47,
    UnknownCa = 48,
    AccessDenied = 49,
    InsufficientSecurity = 71,
    InternalError = 80,
    UserCanceled = 90,
    CertificateRequired = 116,
    Max = 255
}