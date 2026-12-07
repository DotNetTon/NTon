using System.Net;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.TL;

namespace NTon.Adnl.Tests;

public class AdnlUdpClientMock(
    AdnlUdpServer<AdnlUdpClientMock> udpServer,
    IAdnlNode peerNode,
    IPEndPoint remoteEndPoint,
    AdnlClientType clientType
) : AdnlUdpClient<AdnlUdpClientMock>(udpServer, peerNode, remoteEndPoint, clientType)
{
    protected override ITLSchema HandleQuery(ITLSchema request)
    {
        return AdnlPing.CreateRandom();
    }
    protected override ITLSchema HandleCustom(ITLSchema request)
    {
        return AdnlPing.CreateRandom();
    }
}