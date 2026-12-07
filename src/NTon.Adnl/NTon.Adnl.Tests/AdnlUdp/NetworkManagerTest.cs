using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading.Channels;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Tests.Helpers;

namespace NTon.Adnl.Tests.AdnlUdp;

public class NetworkManagerTest : IAsyncDisposable
{
    private readonly IPEndPoint _localEndPoint = new(
        IPAddress.Loopback,
        RandomNumberGenerator.GetInt32(IPEndPoint.MinPort, IPEndPoint.MaxPort)
    );
    private readonly TestLoggerFactory _loggerFactory = new();
    private readonly Channel<AdnlUdpPacket> _channel;
    private readonly AdnlUdpNetworkManager _networkManager;
    private bool _isDisposed;
    public NetworkManagerTest()
    {
        AdnlSocketEndPoint socketEndPoint = new()
        {
            LocalEndPoint = _localEndPoint,
            PublicEndPoint = _localEndPoint
        };

        _channel = Channel.CreateUnbounded<AdnlUdpPacket>(new()
        {
            AllowSynchronousContinuations = false,
            SingleWriter = true,
            SingleReader = false
        });
        _networkManager = new(
            new() { EndPoint = socketEndPoint },
            _channel.Writer,
            _loggerFactory
        );
        _networkManager.Start();

        Assert.Equal(_localEndPoint, _networkManager.LocalEndPoint);
    }

    [Fact]
    public async Task ReceivedDataIsTooShort()
    {
        Task assertTask = _loggerFactory.Default.AssertLog(
     "An incoming data is too short."
        );

        await _networkManager.SendPacket(
            new byte[ClientChannel.PacketHeaderSize],
            _localEndPoint,
            TestContext.Current.CancellationToken
        );
        await assertTask;
        Assert.Equal(_networkManager.ReceiveBuffers.PoolSize - 1, _networkManager.ReceiveBuffers.AvailableCount);
    }

    [Fact]
    public async Task SendMaxDataSize()
    {
        await _networkManager.SendPacket(
            new byte[AdnlUdpPacket.MaxDataSizeReserved],
            _localEndPoint,
            TestContext.Current.CancellationToken
        );
        AdnlUdpPacket packet = await _channel.Reader.ReadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(AdnlUdpPacket.MaxDataSizeReserved, packet.Data.Length);
        Assert.Equal(_networkManager.ReceiveBuffers.PoolSize - 2, _networkManager.ReceiveBuffers.AvailableCount);

        packet.ReturnBuffer();
        Assert.Equal(_networkManager.ReceiveBuffers.PoolSize - 1, _networkManager.ReceiveBuffers.AvailableCount);
    }

    [Fact]
    public async Task DontFramgmentOutgoingPacket()
    {
        byte[] sentData = RandomNumberGenerator.GetBytes(ushort.MaxValue);

        await Assert.ThrowsAsync<SocketException>(
            async () => await _networkManager.SendPacket(
                sentData,
                _localEndPoint,
                TestContext.Current.CancellationToken
            )
        );
    }

    [Fact]
    public void ArrayPoolRent()
    {
        AdnlUdpArrayPool arrayPool = new(100);

        byte[] buffer = arrayPool.Rent();
        Assert.Equal(arrayPool.PoolSize - 1, arrayPool.AvailableCount);

        arrayPool.Return(buffer);
        Assert.Equal(arrayPool.PoolSize, arrayPool.AvailableCount);
    }
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _channel.Writer.Complete();
            await _channel.Reader.Completion.ConfigureAwait(false);

            _networkManager.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}