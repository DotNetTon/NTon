namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/Settings.html#listener-parameters"/>
public enum QuicParamListener : uint
{
    LocalAddress   = 0x04000000,
    Stats          = 0x04000001,
    CibirId        = 0x04000002,
    PartitionIndex = 0x04000005,
    DosModeEvents  = 0x04000004
}