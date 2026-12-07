using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.TL;

namespace NTon.Adnl.Tests.AdnlUdp;

public class ResolvePublicIpTest
{
    private readonly IPEndPoint _localEndPoint = new(
        IPAddress.Any,
        RandomNumberGenerator.GetInt32(IPEndPoint.MinPort, IPEndPoint.MaxPort)
    );
    private readonly IPEndPoint _publicEndPoint = new(
        IPAddress.Loopback,
        RandomNumberGenerator.GetInt32(IPEndPoint.MinPort, IPEndPoint.MaxPort)
    );
    private readonly Mock<IPublicIPResolver> _publicIPResolver = new();
    public ResolvePublicIpTest()
    {
        _publicIPResolver
            .Setup(x => x.ResolveAsync(It.IsAny<Socket>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_publicEndPoint);
    }

    [Fact]
    public void BeforeStart()
    {
        AdnlUdpServerConfig config = new()
        {
            EndPoint = new()
            {
                LocalEndPoint = _localEndPoint,
                PublicEndPoint = _publicEndPoint,
                PublicIPResolver = _publicIPResolver.Object
            }
        };
        Mock<AdnlUdpServer<AdnlUdpClientMock>> udpServer = GetMock(config);

        Assert.Equal(_localEndPoint, udpServer.Object.LocalEndPoint);
        Assert.Equal(_localEndPoint, udpServer.Object.PublicEndPoint);
        Assert.Empty(udpServer.Object.AdnlNode.AddressList.Addresses);
        _publicIPResolver.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Skip()
    {
        AdnlUdpServerConfig config = new()
        {
            EndPoint = new()
            {
                LocalEndPoint = _localEndPoint,
                PublicEndPoint = _publicEndPoint,
                PublicIPResolver = _publicIPResolver.Object
            }
        };
        Mock<AdnlUdpServer<AdnlUdpClientMock>> udpServer = GetMock(config);

        Assert.True(await udpServer.Object.Start());
        Assert.Equal(_localEndPoint, udpServer.Object.LocalEndPoint);
        Assert.Equal(_publicEndPoint, udpServer.Object.PublicEndPoint);
        AssertNodeInfo(udpServer.Object.AdnlNode, _publicEndPoint);
        _publicIPResolver.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Resolve()
    {
        AdnlUdpServerConfig config = new()
        {
            EndPoint = new()
            {
                LocalEndPoint = _localEndPoint,
                PublicIPResolver = _publicIPResolver.Object
            }
        };
        Mock<AdnlUdpServer<AdnlUdpClientMock>> udpServer = GetMock(config);

        Assert.True(await udpServer.Object.Start());
        Assert.Equal(_localEndPoint, udpServer.Object.LocalEndPoint);
        Assert.Equal(_publicEndPoint, udpServer.Object.PublicEndPoint);
        AssertNodeInfo(udpServer.Object.AdnlNode, _publicEndPoint);
        _publicIPResolver.Verify(x => x.ResolveAsync(
            udpServer.Object.NetworkManager.Socket,
            It.IsAny<CancellationToken>()
        ));
    }
    private static void AssertNodeInfo(AdnlNode node, IPEndPoint publicEndPoint)
    {
        UdpAddress udpAddress = Assert.IsType<UdpAddress>(node.AddressList.Addresses[0]);
        Assert.Equal(udpAddress.IpEndPoint, publicEndPoint);
    }
    private static Mock<AdnlUdpServer<AdnlUdpClientMock>> GetMock(AdnlUdpServerConfig config)
        => new(config, null!) { CallBase = true };
}