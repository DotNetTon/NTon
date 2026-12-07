namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/Settings.html#configuration-parameters"/>
public enum QuicParamConfiguration : uint
{
    Settings                     = 0x03000000,
    TicketKeys                   = 0x03000001,
    VersionSettings              = 0x03000002,
    SchannelCredentialAttributeW = 0x03000003
}