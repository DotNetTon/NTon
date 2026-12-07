using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Moq;
using NTon.Adnl.Connections.Quic;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.Quic;

public class MsQuicConnectionTest : MsQuicBaseTest
{
    private const string ServerName = "targetHost";
    private readonly MsQuicConfiguration _configuration;
    private readonly MsQuicConnection _connection;
    public MsQuicConnectionTest()
    {
        _configuration = new(Registration, Alpn, Settings);
        _connection = CreateConnection();

        QuicAddr localAddress = QuicAddr.FromIpEndPoint(LocalEndPoint);
        QuicAddr remoteAddress = QuicAddr.FromIpEndPoint(RemoteEndPoint);

        Assert.False(_connection.IsConnected);
        Api.Verify(x => x.ConfigurationOpen(
            Registration,
            Alpn,
            Settings,
            out It.Ref<nint>.IsAny
        ));
        Api.Setup(x => x.GetParam(
            _connection,
            (uint)QuicParamConnection.LocalAddress,
            out localAddress
        ));
        Api.Setup(x => x.GetParam(
            _connection,
            (uint)QuicParamConnection.RemoteAddress,
            out remoteAddress
        ));
        Api.VerifyNoOtherCalls();
        Api.Invocations.Clear();
    }

    [Fact]
    public async Task ConnectToSuccess()
    {
        QuicConnectionEventData data = new() { Connected = new() };

        Task connectTask = _connection.ConnectTo(
            _configuration,
            RemoteEndPoint,
            ServerName,
            TestContext.Current.CancellationToken
        ).AsTask();
        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.Connected, ref data)
        );

        await connectTask;

        Assert.Equal(LocalEndPoint, _connection.LocalEndPoint);
        Assert.Equal(RemoteEndPoint, _connection.RemoteEndPoint);
        Assert.True(_connection.IsConnected);
        VerifyConnectTo();
        Api.Verify(x => x.GetParam(
            _connection,
            (uint)QuicParamConnection.LocalAddress,
            out It.Ref<QuicAddr>.IsAny
        ));
        Api.Verify(x => x.GetParam(
            _connection,
            (uint)QuicParamConnection.RemoteAddress,
            out It.Ref<QuicAddr>.IsAny
        ));
        Api.Verify(x => x.GetParam(
            _connection,
            (uint)QuicParamConnection.LocalBidiStreamCount,
            out It.Ref<ushort>.IsAny
        ));
        Api.Verify(x => x.GetParam(
            _connection,
            (uint)QuicParamConnection.LocalUnidiStreamCount,
            out It.Ref<ushort>.IsAny
        ));
    }

    [Fact]
    public async Task ConnectToFailedSetParam()
    {
        QuicStatus status = new(QuicStatusCode.InvalidParameter);

        Api.Setup(x => x.SetParam(
            It.IsAny<MsQuicComponent>(),
            It.IsAny<uint>(),
            ref It.Ref<QuicAddr>.IsAny
        )).Returns(status);

        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(async() => await _connection.ConnectTo(
            _configuration,
            RemoteEndPoint,
            ServerName,
            TestContext.Current.CancellationToken
        ));
        Assert.Equal(status.Code, ex.StatusCode);
        Assert.False(_connection.IsConnected);
        Api.Verify(x => x.SetParam(
            It.IsAny<MsQuicConnection>(),
            It.IsAny<uint>(),
            ref It.Ref<QuicAddr>.IsAny
        ));
    }

    [Fact]
    public async Task ConnectToFailedConnectionStart()
    {
        QuicStatus status = new(QuicStatusCode.InvalidParameter);

        Api.Setup(x => x.ConnectionStart(
            It.IsAny<MsQuicConnection>(),
            It.IsAny<MsQuicConfiguration>(),
            It.IsAny<ushort>(),
            It.IsAny<string?>(),
            It.IsAny<ushort>()
        )).Returns(status);

        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(async() => await _connection.ConnectTo(
            _configuration,
            RemoteEndPoint,
            ServerName,
            TestContext.Current.CancellationToken
        ));
        Assert.Equal(status.Code, ex.StatusCode);
        Assert.False(_connection.IsConnected);
        VerifyConnectTo();
    }

    [Fact]
    public async Task ConnectToCancelByToken()
    {
        using CancellationTokenSource cts = new();

        Task connectTask = _connection.ConnectTo(_configuration, RemoteEndPoint, ServerName, cts.Token).AsTask();

        await cts.CancelAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(() => connectTask);

        Assert.False(_connection.IsConnected);
        VerifyConnectTo();
    }

    [Fact]
    public async Task ConnectToShutdownInitiatedByTransport()
    {
        QuicStatus status = new(QuicStatusCode.Aborted);
        QuicConnectionEventData data = new()
        {
            ShutdownByTransport = new() { Status = status.Status }
        };

        Task connectTask = _connection.ConnectTo(
            _configuration,
            RemoteEndPoint,
            ServerName,
            TestContext.Current.CancellationToken
        ).AsTask();
        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.ShutdownInitiatedByTransport, ref data)
        );

        MsQuicException ex = await Assert.ThrowsAsync<MsQuicException>(() => connectTask);
        Assert.Equal(status.Code, ex.StatusCode);
        Assert.False(_connection.IsConnected);
        VerifyConnectTo();
    }

    [Fact]
    public async Task ConnectToShutdownComplete()
    {
        QuicConnectionEventData data = new() { ShutdownComplete = new() };

        Task connectTask = _connection.ConnectTo(
            _configuration,
            RemoteEndPoint,
            ServerName,
            TestContext.Current.CancellationToken
        ).AsTask();
        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.ShutdownComplete, ref data)
        );

        await Assert.ThrowsAsync<OperationCanceledException>(() => connectTask);

        Assert.False(_connection.IsConnected);
        VerifyConnectTo();
    }

    [Theory]
    [MemberData(nameof(ValidateRpkData))]
    public unsafe void ValidateRpk(PublicKey publicKey, QuicStatusCode eventResult)
    {
        byte[] spki = publicKey.ExportSubjectPublicKeyInfo();

        fixed (byte* spkiPtr = spki)
        {
            QuicBuffer buffer = new()
            {
                Length = (uint)spki.Length,
                Buffer = spkiPtr
            };
            QuicConnectionEventData data = new()
            {
                PeerCertificateReceived = new() { RawPublicKey = &buffer }
            };

            Assert.Equal(
                eventResult,
                _connection.HandleEvent(QuicConnectionEventType.PeerCertificateReceived, ref data)
            );
        }
    }

    [Fact]
    public void OpenStream()
    {
        QuicConnectionEventData data = new()
        {
            StreamsAvailable = new()
            {
                BidirectionalCount = 10,
                UnidirectionalCount = 10
            }
        };

        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.StreamsAvailable, ref data)
        );

        QuicStreamOpenFlags flags = QuicStreamOpenFlags.AppOwnedBuffers;
        IMsQuicStream stream = _connection.OpenStream(flags);

        Assert.Equal(_connection, stream.Connection);
        Assert.False(stream.Incoming);
        Assert.Equal(0UL, stream.Id);
        Assert.False(stream.Started);
        Api.Verify(x => x.StreamOpen(
            _connection,
            flags,
            It.IsAny<nint>(),
            It.IsAny<GCHandle>(),
            out It.Ref<nint>.IsAny
        ));
    }

    [Fact]
    public void OpenStreamAfterDisconnect()
    {
        QuicConnectionEventData data = new() { ShutdownComplete = new() };

        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.ShutdownComplete, ref data)
        );

        MsQuicException ex = Assert.Throws<MsQuicException>(() => _connection.OpenStream());
        Assert.Equal("Connection was disconnected.", ex.Message);
    }

    [Fact]
    public async Task AcceptStream()
    {
        QuicConnectionEventData data = new() { PeerStreamStarted = new() };

        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.PeerStreamStarted, ref data)
        );

        IMsQuicStream stream = await _connection.AcceptStream(TestContext.Current.CancellationToken);

        Assert.Equal(_connection, stream.Connection);
        Assert.True(stream.Incoming);
        Assert.Equal(0UL, stream.Id);
        Assert.False(stream.Started);
        Api.Verify(x => x.SetCallbackHandler(
            (MsQuicStream)stream,
            It.IsAny<nint>(),
            It.IsAny<GCHandle>()
        ));
    }

    [Fact]
    public async Task AcceptStreamOnShutdownComplete()
    {
        QuicConnectionEventData data = new() { ShutdownComplete = new() };

        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.ShutdownComplete, ref data)
        );

        await Assert.ThrowsAsync<TaskCanceledException>(
            async () => await _connection.AcceptStream(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task Shutdown()
    {
        await ConnectToSuccess();

        ulong errorCode = 123;
        QuicConnectionEventData data = new() { ShutdownComplete = new() };

        Task shutdownTask = _connection.Shutdown(errorCode, TestContext.Current.CancellationToken).AsTask();

        Assert.Equal(
            QuicStatusCode.Success,
            _connection.HandleEvent(QuicConnectionEventType.ShutdownComplete, ref data)
        );

        await shutdownTask;

        Assert.False(_connection.IsConnected);
        Api.Verify(x => x.ConnectionShutdown(_connection, QuicConnectionShutdownFlags.None, errorCode));
    }

    [Fact]
    public async Task ShutdownCancel()
    {
        await ConnectToSuccess();

        using CancellationTokenSource cts = new();
        Task shutdownTask = _connection.Shutdown(cancellationToken: cts.Token).AsTask();

        await cts.CancelAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(() => shutdownTask);

        Assert.True(_connection.IsConnected);
        Api.Verify(x => x.ConnectionShutdown(
            _connection,
            QuicConnectionShutdownFlags.None,
            0x0B
        ));
    }

    [Fact]
    public async Task DisposeConnection()
    {
        await ConnectToSuccess();

        _connection.Dispose();

        Assert.False(_connection.IsConnected);
        Api.Verify(x => x.ConnectionClose(_connection));
    }
    private void VerifyConnectTo()
    {
        QuicAddr quicAddr = QuicAddr.FromIpEndPoint(RemoteEndPoint);

        Api.Verify(x => x.SetParam(
            It.IsAny<MsQuicConnection>(),
            It.IsAny<uint>(),
            ref It.Ref<QuicAddr>.IsAny
        ));
        Api.Verify(x => x.ConnectionStart(
            _connection,
            _configuration,
            (ushort)quicAddr.Family,
            ServerName,
            (ushort)RemoteEndPoint.Port
        ));
    }
    public static IEnumerable<object[]> ValidateRpkData()
    {
        PublicKey wrongPublicKey1 = new PubED25519 { Key = Hash.CreateRandom() }.ToNativePublicKey();
        PublicKey wrongPublicKey2 = new(new Oid("1.3.101.113"), null, PublicKey.EncodedKeyValue);

        return
        [
            [PublicKey, QuicStatusCode.Success],
            [wrongPublicKey1, QuicStatusCode.BadCertificate],
            [wrongPublicKey2, QuicStatusCode.BadCertificate]
        ];
    }
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
        _configuration.Dispose();
    }
}