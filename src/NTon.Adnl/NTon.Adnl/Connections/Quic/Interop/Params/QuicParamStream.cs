namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/Settings.html#stream-parameters"/>
public enum QuicParamStream : uint
{
    Id                  = 0x08000000,
    RttLength           = 0x08000001,
    IdealSendBufferSize = 0x08000002,
    Priority            = 0x08000003,
    Statistics          = 0X08000004,
    ReliableOffset      = 0x08000005
}