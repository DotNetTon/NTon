using System.Net;
using System.Net.Sockets;
using NTon.Adnl.Connections;

namespace NTon.Adnl.Tests.PublicIPResolver;

public class IcanhazipTest
{
    private readonly IcanhazipIPResolver _resolver = new();

    [Fact]
    public async Task EmptyLocalEndPoint()
    {
        ArgumentException ex = await Assert.ThrowsAsync<ArgumentException>(
            () => _resolver.ResolveAsync(
                new Socket(SocketType.Stream, ProtocolType.Tcp),
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("Socket doesn't have a local endpoint. (Parameter 'socket')", ex.Message);
    }

    [Fact]
    public async Task NotResolveLoopback()
    {
        TcpClient tcpClient = new(new IPEndPoint(IPAddress.Loopback, 0));
        IPEndPoint localEndPoint = (IPEndPoint)tcpClient.Client.LocalEndPoint!;
        IPEndPoint publicEndPoint1 = await _resolver.ResolveAsync(
            tcpClient.Client,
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
    public async Task TcpSocketOnly()
    {
        UdpClient udpClient = new(new IPEndPoint(IPAddress.Loopback, 0));

        ArgumentException ex = await Assert.ThrowsAsync<ArgumentException>(() => _resolver.ResolveAsync(
                udpClient.Client,
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("The socket should be of the TCP protocol. (Parameter 'socket')", ex.Message);
    }
}