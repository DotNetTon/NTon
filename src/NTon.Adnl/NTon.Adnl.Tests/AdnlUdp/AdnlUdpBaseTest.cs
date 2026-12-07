using System.Net;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Tests.Helpers;
using NTon.Adnl.TL;

namespace NTon.Adnl.Tests.AdnlUdp;

public class AdnlUdpBaseTest : IAsyncLifetime
{
    internal Mock<AdnlUdpServer<AdnlUdpClientMock>> UdpServer { get; }
    public TestLoggerFactory TestLoggerFactory { get; } = new();
    public IPEndPoint ServerEndPoint { get; }
    public Dictionary<Hash, Mock<AdnlUdpClientMock>> ClientMocks { get; } = [];
    public RemotePeer RemotePeer { get; }

    private bool _isDisposed;
    public AdnlUdpBaseTest()
    {
        AdnlUdpServerConfig config = new()
        {
            EndPoint = new IPEndPoint(IPAddress.Loopback, 0)
        };

        UdpServer = new(config, TestLoggerFactory) { CallBase = true };
        UdpServer
            .Setup(x => x.ClientFactory(
                It.IsAny<IAdnlNode>(),
                It.IsAny<IPEndPoint>(),
                It.IsAny<AdnlClientType>()
            ))
            .Returns(ClientFactory);

        ServerEndPoint = UdpServer.Object.NetworkManager.LocalEndPoint;
        RemotePeer = new(UdpServer.Object);
    }
    public async ValueTask InitializeAsync()
    {
        Assert.Empty(UdpServer.Object.AdnlNode.AddressList.Addresses);

        await UdpServer.Object.Start();

        UdpServer.Verify(x => x.Start());
        UdpServer.VerifyNoOtherCalls();
        UdpServer.Invocations.Clear();
    }
    protected AdnlUdpClientMock ClientFactory(IAdnlNode peerNode, IPEndPoint remoteEndPoint, AdnlClientType clientType)
    {
        Mock<AdnlUdpClientMock> client = new(UdpServer.Object, peerNode, remoteEndPoint, clientType)
        {
            CallBase = true
        };

        ClientMocks.Add(peerNode.Id.GetHash(), client);

        return client.Object;
    }
    protected Task SendData(byte[] data) => RemotePeer.SendTo(data, ServerEndPoint);

    /// <summary>
    /// Sends packet to <see cref="UdpServer">ADNL UDP server</see> from <see cref="RemotePeer"/>.
    /// </summary>
    protected Task SendRootPacket(PacketContents packet)
        => RemotePeer.SendRootPacket(packet, UdpServer.Object.Keys.PublicKey, ServerEndPoint);

    /// <summary>
    /// Requests channel from <see cref="RemotePeer"/> to <see cref="UdpServer">ADNL UDP server</see>.
    /// </summary>
    protected Task RequestChannel()
        => RemotePeer.RequestChannel(UdpServer.Object.Keys.PublicKey, ServerEndPoint);
    public async ValueTask DisposeAsync()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            foreach (Mock<AdnlUdpClientMock> client in ClientMocks.Values)
                client.VerifyNoOtherCalls();

            UdpServer.VerifyNoOtherCalls();
            await UdpServer.Object.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }
}