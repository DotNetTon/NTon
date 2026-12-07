using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using NTon.Adnl.Connections;

namespace NTon.Adnl.Tests.PublicIPResolver;

public class StunTest : IDisposable
{
    private readonly StunResolver _resolver;
    private readonly UdpClient _udpClient;
    private readonly UdpClient _stunServer;
    private readonly IPEndPoint _clientEndPoint;
    private bool _isDisposed;
    public StunTest()
    {
        _stunServer = new(new IPEndPoint(IPAddress.Loopback, 0));
        _udpClient = new(new IPEndPoint(IPAddress.Any, 0));

        IPEndPoint stunServerEndPoint = (IPEndPoint)_stunServer.Client.LocalEndPoint!;
        IPEndPoint udpClientEndPoint = (IPEndPoint)_udpClient.Client.LocalEndPoint!;
        DnsEndPoint stunServerDnsEndPoint = new(stunServerEndPoint.Address.ToString(), stunServerEndPoint.Port);

        _resolver = new([stunServerDnsEndPoint]);
        _clientEndPoint = new(IPAddress.Loopback, udpClientEndPoint.Port);
    }

    [Fact]
    public async Task EmptyLocalEndPoint()
    {
        ArgumentException ex = await Assert.ThrowsAsync<ArgumentException>(
            () => _resolver.ResolveAsync(
                new Socket(SocketType.Dgram, ProtocolType.Udp),
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("Socket doesn't have a local endpoint. (Parameter 'socket')", ex.Message);
    }

    [Fact]
    public async Task NotResolveLoopback()
    {
        UdpClient udpClient = new(new IPEndPoint(IPAddress.Loopback, 0));
        IPEndPoint localEndPoint = (IPEndPoint)udpClient.Client.LocalEndPoint!;
        IPEndPoint publicEndPoint1 = await _resolver.ResolveAsync(
            udpClient.Client,
            TestContext.Current.CancellationToken
        );
        IPEndPoint publicEndPoint2 = await _resolver.ResolveAsync(
            localEndPoint,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(localEndPoint, publicEndPoint1);
        Assert.Equal(localEndPoint, publicEndPoint2);
    }

    [Fact]
    public async Task UdpSocketOnly()
    {
        TcpClient tcpClient = new(new IPEndPoint(IPAddress.Loopback, 0));

        ArgumentException ex = await Assert.ThrowsAsync<ArgumentException>(() => _resolver.ResolveAsync(
                tcpClient.Client,
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("The socket should be of the UDP protocol. (Parameter 'socket')", ex.Message);
    }

    [Fact]
    public async Task SuccessResolve()
    {
        IPAddress publicIdAddress = IPAddress.Parse("192.168.1.1");
        int port = 11000;
        Task<IPEndPoint> resolveTask = _resolver.ResolveAsync(
            _udpClient.Client,
            TestContext.Current.CancellationToken
        );
        UdpReceiveResult result = await _stunServer.ReceiveAsync(TestContext.Current.CancellationToken);

        Assert.Equal(20, result.Buffer.Length);

        Assert.Equal(0x00010000U, BinaryPrimitives.ReadUInt32BigEndian(result.Buffer));
        Assert.Equal(StunResolver.Magic, BinaryPrimitives.ReadUInt32BigEndian(result.Buffer.AsSpan(4)));

        Memory<byte> transactionId = result.Buffer.AsMemory(8);
        Assert.False(transactionId.Span.SequenceEqual(new byte[transactionId.Length]));

        byte[] response = new byte[32];
        BinaryPrimitives.WriteUInt32BigEndian(response, 0x0101000C); // type and payload length
        BinaryPrimitives.WriteUInt32BigEndian(response.AsSpan(4), StunResolver.Magic);
        transactionId.Span.CopyTo(response.AsSpan(8, transactionId.Length));
        BinaryPrimitives.WriteUInt16BigEndian(response.AsSpan(20), 0x0020); // attribute type
        BinaryPrimitives.WriteUInt16BigEndian(response.AsSpan(22), 0x0008); // attribute length
        BinaryPrimitives.WriteUInt16BigEndian(response.AsSpan(24), 0x0001); // address family
        BinaryPrimitives.WriteUInt16BigEndian(response.AsSpan(26), (ushort)(port ^ (StunResolver.Magic >> 16))); // port
        BinaryPrimitives.WriteUInt32BigEndian(response.AsSpan(28), (uint)publicIdAddress.ToInt64() ^ StunResolver.Magic); // IP address

        await _stunServer.SendAsync(response, _clientEndPoint, TestContext.Current.CancellationToken);
        IPEndPoint publicEndPoint = await resolveTask;

        Assert.Equal(port, publicEndPoint.Port);
        Assert.Equal(publicIdAddress, publicEndPoint.Address);
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _udpClient.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}