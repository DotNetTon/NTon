namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/Settings.html#connection-parameters"/>
public enum QuicParamConnection : uint
{
    QuicVersion            = 0x05000000,
    LocalAddress           = 0x05000001,
    RemoteAddress          = 0x05000002,
    IdealProcessor         = 0x05000003,
    Settings               = 0x05000004,
    Statistics             = 0x05000005,
    StatisticsPlat         = 0x05000006,
    ShareUdpBinding        = 0x05000007,
    LocalBidiStreamCount   = 0x05000008,
    LocalUnidiStreamCount  = 0x05000009,
    MaxStreamIds           = 0x0500000A,
    CloseReasonPhrase      = 0x0500000B,
    StreamSchedulingScheme = 0x0500000C,
    DatagramReceiveEnabled = 0x0500000D,
    DatagramSendEnabled    = 0x0500000E,
    Disable1RttEncryption  = 0x0500000F,
    ResumptionTicket       = 0x05000010,
    PeerCertificateValid   = 0x05000011,
    LocalInterface         = 0x05000012,
    TlsSecrets             = 0x05000013,
    VersionSettings        = 0x05000014,
    CibirId                = 0x05000015,
    StatisticsV2           = 0x05000016,
    StatisticsV2Plat       = 0x05000017,
    OrigDestCid            = 0x05000018,
    SendDscp               = 0x05000019,
    NetworkStatistics      = 0x05000020,
    CloseAsync             = 0x0500001A
}