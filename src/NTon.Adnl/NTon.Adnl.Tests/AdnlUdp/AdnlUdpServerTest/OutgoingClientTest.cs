using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.AdnlUdp;

public class OutgoingClientTest : AdnlUdpBaseTest
{
    [Fact]
    public void WrongPublicKeyType()
    {
        AdnlNode peerNode = new()
        {
            Id = new PubOverlay { Name = Hash.CreateRandom() },
            AddressList = new() { Addresses = [] }
        };

        AssertConnectException<ArgumentException>(
            peerNode,
            0,
            $"The public key of the node must be assigned by the '{nameof(IPubCipherKey)}' interface. " +
            $"'{peerNode.Id.GetType().Name}' was passed. " +
            $"(Parameter 'peerNode')"
        );
    }

    [Fact]
    public void EmptyAddressList()
    {
        AdnlNode peerNode = new()
        {
            Id = RemotePeer.Node.Id,
            AddressList = new() { Addresses = [] }
        };

        AssertConnectException<ArgumentException>(
            peerNode,
            0,
            $"The node must contain at least one address. " +
            $"(Parameter 'peerNode')"
        );
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void WrongAddressIndex(int addressIndex)
    {
        AssertConnectException<ArgumentOutOfRangeException>(
            RemotePeer.Node,
            addressIndex,
            $"The specified address index is outside the address list of the node. " +
            $"The list size is {RemotePeer.Node.AddressList.Addresses.Count}, " +
            $"and the specified index is {addressIndex}. " +
            $"(Parameter 'addressIndex')"
        );
    }

    [Fact]
    public void WrongAddressType()
    {
        AdnlNode peerNode = new()
        {
            Id = RemotePeer.Node.Id,
            AddressList = new() { Addresses = [Reverse.Instance] }
        };

        AssertConnectException<ArgumentException>(
            peerNode,
            0,
            $"The node's address with index '0' " +
            $"must be assigned by the '{nameof(IAdnlEndPoint)}' interface. " +
            $"'{peerNode.AddressList.Addresses[0].GetType().Name}' was passed. " +
            $"(Parameter 'peerNode')"
        );
    }
    private void AssertConnectException<T>(IAdnlNode peerNode, int addressIndex, string exMessage)
        where T : Exception
    {
        T ex = Assert.Throws<T>(() => UdpServer.Object.GetOrAddClient(
            peerNode,
            addressIndex
        ));
        Assert.Equal(exMessage, ex.Message);
    }

    [Fact]
    public void SuccessAdd()
    {
        Mock<AdnlUdpClientMock> clientMock = InternalAddClient();

        Assert.Single(UdpServer.Object.Clients);
        Assert.True(UdpServer.Object.Clients.TryGetValue(RemotePeer.Node.Id.GetHash(), out _));
        Assert.Equal(0, UdpServer.Object.Clients.ChannelCount);

        Assert.Null(clientMock.Object.Channel);
        Assert.NotEqual(UdpServer.Object.Keys, clientMock.Object.RootChannel.Keys);
        Assert.Equal(RemotePeer.Node, clientMock.Object.Node);
        Assert.Equal(clientMock.Object.Node.Id, clientMock.Object.PublicKey);
        Assert.Equal(RemotePeer.EndPoint, clientMock.Object.RemoteEndPoint);
        Assert.NotEqual(0, clientMock.Object.CreateDate);
        Assert.True(clientMock.Object.CreateDate <= (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.Equal(DateTimeOffset.UnixEpoch, clientMock.Object.LastReceiveTime);
        Assert.Equal(DateTimeOffset.UnixEpoch, clientMock.Object.LastSendTime);
        Assert.Equal(AdnlClientType.Outgoing, clientMock.Object.Type);
        Assert.Equal(0, clientMock.Object.QueryManager.Count);
        Assert.False(clientMock.Object.IsConnected);
        clientMock.VerifyGet(x => x.IsConnected);
    }

    [Fact]
    public void GetExistedClient()
    {
        SuccessAdd();
        SuccessAdd();
    }

    [Fact]
    public async Task SendChannelRequest()
    {
        Mock<AdnlUdpClientMock> clientMock = InternalAddClient();
        ITLSchema request = AdnlPing.CreateRandom();
        Hash queryId = Hash.CreateRandom();
        CancellationToken cancellationToken = CancellationToken.None;
        AdnlNode serverNode = UdpServer.Object.AdnlNode;
        Task<AdnlPong> response = clientMock.Object.ExecuteQuery<AdnlPong>(request, queryId, cancellationToken);
        PacketContents sentPacket = await RemotePeer.ReceiveRootPacket();
        bool fromShort = false;

        if (!fromShort)
        {
            Assert.Equal(serverNode.Id, sentPacket.From);
        }
        else
        {
            Assert.Equal(UdpServer.Object.AdnlNode.IdShort, sentPacket.FromShort);
        }

        Assert.Null(sentPacket.Message);
        Assert.NotNull(sentPacket.Messages);
        Assert.Equal(2, sentPacket.Messages.Count);
        Assert.Equal(serverNode.AddressList, sentPacket.Addresses);
        Assert.Null(sentPacket.PriorityAddresses);
        Assert.Equal(1UL, sentPacket.SeqNo);
        Assert.Equal(0UL, sentPacket.ConfirmSeqNo);
        Assert.Equal(RemotePeer.Node.AddressList.Version, sentPacket.RecvAddrListVersion);
        Assert.Null(sentPacket.RecvPriorityAddrListVersion);
        Assert.Equal(clientMock.Object.CreateDate, sentPacket.ReinitDate);
        Assert.Equal(RemotePeer.Node.AddressList.ReinitDate, sentPacket.DstReinitDate);
        Assert.NotNull(sentPacket.Signature);
        Assert.False(sentPacket.Signature.IsEmpty);
        Assert.True(sentPacket.VerifySign(UdpServer.Object.Keys.PublicKey));
        Assert.NotEqual(0, sentPacket.Rand1.Length);
        Assert.NotEqual(0, sentPacket.Rand2.Length);

        AdnlQuery query = Assert.IsType<AdnlQuery>(sentPacket.Messages[0]);
        Assert.Equal(request, query.Data.Value);
        Assert.Equal(queryId, query.QueryId);

        AdnlCreateChannel createChannel = Assert.IsType<AdnlCreateChannel>(sentPacket.Messages[1]);
        Assert.NotEqual(UdpServer.Object.Keys.PublicKey.Key, createChannel.Key);
        Assert.NotEqual(0, createChannel.Date);
        Assert.True(createChannel.Date <= (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.True(createChannel.Date >= UdpServer.Object.StartTime);

        Assert.Null(clientMock.Object.Channel);
        Assert.NotEqual(DateTimeOffset.UnixEpoch, clientMock.Object.LastSendTime);
        Assert.Equal(DateTimeOffset.UnixEpoch, clientMock.Object.LastReceiveTime);
        Assert.Equal(1, clientMock.Object.QueryManager.Count);

        clientMock.Verify(x => x.ExecuteQuery<AdnlPong>(
            request,
            queryId,
            cancellationToken
        ));
        clientMock.Verify(x => x.SendMessage(It.IsAny<AdnlQuery>(), cancellationToken));
    }
    private Mock<AdnlUdpClientMock> InternalAddClient()
    {
        AdnlUdpClientMock client = UdpServer.Object.GetOrAddClient(RemotePeer.Node);

        UdpServer.Verify(x => x.ClientFactory(RemotePeer.Node, RemotePeer.EndPoint, AdnlClientType.Outgoing));
        Assert.True(ClientMocks.TryGetValue(RemotePeer.Node.Id.GetHash(), out Mock<AdnlUdpClientMock>? clientMock));

        return clientMock;
    }
}