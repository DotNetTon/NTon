using System.Net.Security;

namespace NTon.Adnl.Connections.Quic.Interop;

internal unsafe class MsQuicConfiguration : MsQuicComponent, IMsQuicConfiguration
{
    public MsQuicConfiguration(MsQuicRegistration registration, SslApplicationProtocol alpn, QuicSettings settings)
        : base(registration.Api)
    {
        Api.ConfigurationOpen(registration, alpn, settings, out QuicHandle* quicHandle).ThrowIfFail();
        Handle = quicHandle;
    }
    public void LoadCredential(QuicCredentialConfig config) => Api.ConfigurationLoadCredential(this, config).ThrowIfFail();
    protected override void Dispose(bool disposing)
    {
        Api.ConfigurationClose(this);
        base.Dispose(disposing);
    }
}