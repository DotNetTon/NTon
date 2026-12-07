namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/Settings.html#global-parameters"/>
public enum QuicParamGlobal : uint
{
    RetryMemoryPercent   = 0x01000000,
    SupportedVersions    = 0x01000001,
    LoadBalancingMode    = 0x01000002,
    PerfCounters         = 0x01000003,
    LibraryVersion       = 0x01000004,
    Settings             = 0x01000005,
    GlobalSettings       = 0x01000006,
    VersionSettings      = 0x01000007,
    LibraryGitHash       = 0x01000008,
    ExecutionConfig      = 0x01000009,
    TlsProvider          = 0x0100000A,
    StatelessResetKey    = 0x0100000B,
    StatisticsV2Sizes    = 0x0100000C,
    StatelessRetryConfig = 0x0100000D,
    XdpMapConfig         = 0x0100000E
}