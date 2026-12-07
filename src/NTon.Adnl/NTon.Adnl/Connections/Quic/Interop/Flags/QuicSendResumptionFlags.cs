namespace NTon.Adnl.Connections.Quic.Interop;

[Flags]
public enum QuicSendResumptionFlags
{
    None = 0x0000,
    Final = 0x0001
}