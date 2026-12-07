using System.Net.Security;
using System.Runtime.InteropServices;
using Moq;
using NTon.Adnl.Connections.Quic.Interop;

namespace NTon.Adnl.Tests.Quic;

public class MsQuicListenerTest : MsQuicBaseTest
{
    private readonly MsQuicListener _listener;
    public MsQuicListenerTest()
    {
        _listener = (MsQuicListener)Registration.CreateListener(Alpn, Settings);

        Assert.Equal(Alpn, _listener.Alpn);
        Assert.NotEqual(_listener.ListenerConfiguration, _listener.ConnectionConfiguration);
        Assert.False(_listener.DosModeEnabled);

        Api.Verify(x => x.ConfigurationOpen(
            Registration,
            Alpn,
            Settings,
            out It.Ref<nint>.IsAny
        ), Times.Exactly(2));
        Api.Verify(x => x.ListenerOpen(
            Registration,
            It.IsAny<nint>(),
            It.IsAny<GCHandle>(),
            out It.Ref<nint>.IsAny
        ));
        Api.VerifyNoOtherCalls();
        Api.Invocations.Clear();
    }

    [Fact]
    public void Start()
    {
        _listener.Start(QuicAddr.FromIpEndPoint(LocalEndPoint));

        Api.Verify(x => x.ListenerStart(_listener, Alpn, It.IsAny<QuicAddr>()));
    }

    [Fact]
    public void StartFailed()
    {
        QuicStatus status = new(QuicStatusCode.AddressInUse);
        Api.Setup(x => x.ListenerStart(
            It.IsAny<MsQuicListener>(),
            It.IsAny<SslApplicationProtocol>(),
            It.IsAny<QuicAddr>()
        )).Returns(status);

        MsQuicException ex = Assert.Throws<MsQuicException>(
            () => _listener.Start(QuicAddr.FromIpEndPoint(LocalEndPoint))
        );

        Assert.Equal(ex.StatusCode, status.Code);
        Api.Verify(x => x.ListenerStart(_listener, Alpn, It.IsAny<QuicAddr>()));
    }

    [Fact]
    public async Task ConnectTo()
    {

    }
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _listener.Dispose();
    }
}