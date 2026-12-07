namespace NTon.Adnl.Connections.Quic.Interop;

[Flags]
public enum QuicAllowedCipherSuiteFlags
{
    None = 0x0,
    Aes128GcmSha256 = 0x1,
    Aes256GcmSha384 = 0x2,
    Chacha20Poly1305Sha256 = 0x4
}