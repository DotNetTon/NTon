using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Moq;
using NTon.Adnl.Connections.Quic;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Base.TL.Keys;
using NTon.Utils;

namespace NTon.Adnl.Tests.Quic;

public abstract class MsQuicBaseTest : IDisposable
{
    protected static SslApplicationProtocol Alpn { get; } = new("test");
    protected static QuicSettings Settings { get; } = new();
    protected static IPEndPoint LocalEndPoint { get; } = new(IPAddress.Parse("1.2.3.4"), 1234);
    protected static IPEndPoint RemoteEndPoint { get; } = new(IPAddress.Parse("4.3.2.1"), 4321);
    protected static PublicKey PublicKey { get; } = new PubED25519 { Key = Hash.CreateRandom() }.ToNativePublicKey();
    internal Mock<IMsQuicApiSafe> Api { get; } = new();
    internal FixedArrayPool<byte> ArrayPool { get; } = new(128, 10);
    internal MsQuicRegistration Registration { get; }

    private bool _isDisposed;
    protected unsafe MsQuicBaseTest()
    {
        Registration = new(new MsQuicApiMock(Api.Object), null)
        {
            DefaultBufferSize = ArrayPool.ArraySize,
            ArrayPool = ArrayPool
        };
    }
    internal MsQuicConnection CreateConnection()
    {
        MsQuicConnection connection = new(Registration, PublicKey);

        Assert.False(connection.Incoming);
        Assert.Null(connection.LocalEndPoint);
        Assert.Null(connection.RemoteEndPoint);
        Assert.Null(connection.PublicKey);
        Assert.Equal(0, connection. IdealProcessor);
        Api.Verify(x => x.ConnectionOpen(
            Registration,
            It.IsAny<nint>(),
            It.IsAny<GCHandle>(),
            out It.Ref<nint>.IsAny
        ));

        return connection;
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        if (disposing)
        {
            Api.VerifyNoOtherCalls();
            Registration.Dispose();
        }
    }
}