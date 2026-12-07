using System.Buffers;
using System.Net.Security;
using NTon.Logging;

namespace NTon.Adnl.Connections.Quic.Interop;

internal sealed unsafe class MsQuicRegistration : MsQuicComponent, IMsQuicRegistration
{
    public int DefaultBufferSize
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(DefaultBufferSize));

            field = value;
        }
    } = 1048576; // 1MB
    public ArrayPool<byte> ArrayPool { get; set; } = ArrayPool<byte>.Shared;
    public MsQuicRegistration(IMsQuicApi api, QuicHandle* quicHandle) : base(api) => Handle = quicHandle;
    public IMsQuicListener CreateListener(
        SslApplicationProtocol alpn,
        QuicSettings settings,
        ILoggerFactory? loggerFactory = null
    ) => new MsQuicListener(this, alpn, settings, loggerFactory);
    protected override void Dispose(bool disposing)
    {
        Api.RegistrationClose(this);
        base.Dispose(disposing);
    }
}