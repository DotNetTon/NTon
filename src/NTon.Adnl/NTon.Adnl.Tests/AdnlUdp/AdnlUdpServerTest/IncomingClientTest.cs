using Moq;
using Moq.Protected;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Utils;

namespace NTon.Adnl.Tests.AdnlUdp;

public class IncomingClientTest : AdnlUdpBaseTest
{
    [Fact]
    public async Task PacketWithoutPublicKey()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
     "An incoming root packet doesn't contain a public key."
        );
        PacketContents packet = new PacketContents().Sign(RemotePeer.Keys);

        await SendRootPacket(packet);
        await assertTask;

        Assert.Empty(UdpServer.Object.Clients);
    }

    [Fact]
    public async Task PacketNotCipherPublicKey()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
     "An incoming root packet doesn't contain a public key."
        );
        PacketContents packet = new PacketContents
        {
            From = new PubOverlay { Name = Hash.CreateRandom() }
        }.Sign(RemotePeer.Keys);

        await SendRootPacket(packet);
        await assertTask;

        Assert.Empty(UdpServer.Object.Clients);
    }

    [Fact]
    public async Task NewClientPacketEmptySignature()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Invalid signature of a {nameof(PacketContents)} data."
        );
        PacketContents packet = new()
        {
            From = RemotePeer.Keys.PublicKey,
        };

        await SendRootPacket(packet);
        await assertTask;

        Assert.Empty(UdpServer.Object.Clients);
    }

    [Fact]
    public async Task NewClientPacketWrongSignature()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Invalid signature of a {nameof(PacketContents)} data."
        );
        PacketContents packet = new PacketContents
        {
            From = RemotePeer.Keys.PublicKey,
        }.Sign(UdpServer.Object.Keys);

        await SendRootPacket(packet);
        await assertTask;

        Assert.Empty(UdpServer.Object.Clients);
    }

    [Fact]
    public async Task SuccessAdd()
    {
        ITLSchema customData = AdnlPing.CreateRandom();
        PacketContents packet = new PacketContents
        {
            From = RemotePeer.Keys.PublicKey,
            Message = new AdnlCustom { Data = new(customData) },
            Addresses = RemotePeer.Node.AddressList,
            SeqNo = 1,
            ConfirmSeqNo = 0
        }.Sign(RemotePeer.Keys);

        await SendRootPacket(packet);
        await RemotePeer.Client.ReceiveAsync(TestContext.Current.CancellationToken);

        Assert.Single(UdpServer.Object.Clients);
        Assert.True(UdpServer.Object.Clients.TryGetValue(RemotePeer.Node.Id.GetHash(), out AdnlUdpClientMock? client));
        Assert.Equal(0, UdpServer.Object.Clients.ChannelCount);

        Assert.Null(client.Channel);
        Assert.NotEqual(UdpServer.Object.Keys, client.RootChannel.Keys);
        Assert.Equal(RemotePeer.Node, client.Node);
        Assert.Equal(client.Node.Id, client.PublicKey);
        Assert.Equal(RemotePeer.EndPoint, client.RemoteEndPoint);
        Assert.NotEqual(0, client.CreateDate);
        Assert.True(client.CreateDate <= (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.NotEqual(default, client.LastReceiveTime);
        Assert.True(client.LastReceiveTime <= DateTime.UtcNow);
        Assert.NotEqual(default, client.LastSendTime);
        Assert.True(client.LastSendTime <= DateTime.UtcNow);
        Assert.Equal(AdnlClientType.Incoming, client.Type);
        Assert.Equal(0, client.QueryManager.Count);
        Assert.False(client.IsConnected);

        UdpServer.Verify(x => x.ClientFactory(RemotePeer.Node, RemotePeer.EndPoint, AdnlClientType.Incoming));
        Assert.True(ClientMocks.TryGetValue(RemotePeer.Node.Id.GetHash(), out Mock<AdnlUdpClientMock>? clientMock));
        clientMock.VerifyGet(x => x.IsConnected);
        clientMock.Protected().Verify("HandleCustom", Times.Once(), customData);
    }

    [Fact]
    public async Task ExistClientPacketWrongPublicKey()
    {
        await SuccessAdd();

        Hash peerPublicKeyHash = Hash.CreateRandom();
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"An incoming root packet contains short ID '{peerPublicKeyHash.ToString(BytesEncoding.Base64)}', " +
            $"but root client doesn't exist in clients list with this ID."
        );
        PacketContents packet = new()
        {
            FromShort = new() { Id = peerPublicKeyHash }
        };

        await SendRootPacket(packet);
        await assertTask;

        Assert.Single(UdpServer.Object.Clients);
    }

    [Fact]
    public async Task ExistClientPacketEmptySignature()
    {
        await SuccessAdd();

        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Invalid signature of a {nameof(PacketContents)} data."
        );
        PacketContents packet = new()
        {
            FromShort = new() { Id = RemotePeer.Keys.PublicKey.GetHash() }
        };

        await SendRootPacket(packet);
        await assertTask;

        Assert.Single(UdpServer.Object.Clients);
    }

    [Fact]
    public async Task ExistClientPacketWrongSignature()
    {
        await SuccessAdd();

        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Invalid signature of a {nameof(PacketContents)} data."
        );
        PacketContents packet = new PacketContents
        {
            FromShort = new() { Id = RemotePeer.Keys.PublicKey.GetHash() }
        }.Sign(UdpServer.Object.Keys);

        await SendRootPacket(packet);
        await assertTask;

        Assert.Single(UdpServer.Object.Clients);
    }

    [Fact]
    public async Task ReceiveChannelRequest()
    {
        AdnlEd25519KeyPair channelKeys = new();
        AdnlNode serverNode = UdpServer.Object.AdnlNode;
        Hash queryId = Hash.CreateRandom();
        ITLSchema queryData = AdnlPing.CreateRandom();
        PacketContents packet = new PacketContents
        {
            From = RemotePeer.Keys.PublicKey,
            Addresses = RemotePeer.Node.AddressList,
            Messages = [
                new AdnlCreateChannel
                {
                    Key = channelKeys.PublicKey.Key,
                    Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                },
                new AdnlQuery
                {
                    QueryId = queryId,
                    Data = new(queryData)
                }
            ],
            SeqNo = 1,
            ConfirmSeqNo = 0
        }.GenerateRand().Sign(RemotePeer.Keys);

        await SendRootPacket(packet);
        PacketContents reciviedPacket = await RemotePeer.ReceiveRootPacket();

        Assert.True(ClientMocks.TryGetValue(RemotePeer.Node.Id.GetHash(), out Mock<AdnlUdpClientMock>? clientMock));
        Assert.Null(reciviedPacket.Message);
        Assert.NotNull(reciviedPacket.Messages);
        Assert.Equal(2, reciviedPacket.Messages.Count);
        Assert.NotNull(reciviedPacket.Addresses);
        Assert.Equal(serverNode.AddressList.Addresses, reciviedPacket.Addresses.Addresses);
        Assert.Equal(clientMock.Object.CreateDate, reciviedPacket.Addresses.ReinitDate);
        Assert.Equal(clientMock.Object.CreateDate, reciviedPacket.Addresses.Version);
        Assert.Null(reciviedPacket.PriorityAddresses);
        Assert.Equal(1UL, reciviedPacket.SeqNo);
        Assert.Equal(1UL, reciviedPacket.ConfirmSeqNo);
        Assert.Equal(RemotePeer.Node.AddressList.Version, reciviedPacket.RecvAddrListVersion);
        Assert.Null(reciviedPacket.RecvPriorityAddrListVersion);
        Assert.Equal(clientMock.Object.CreateDate, reciviedPacket.ReinitDate);
        Assert.Equal(RemotePeer.Node.AddressList.ReinitDate, reciviedPacket.DstReinitDate);
        Assert.NotNull(reciviedPacket.Signature);
        Assert.False(reciviedPacket.Signature.IsEmpty);
        Assert.True(reciviedPacket.VerifySign(UdpServer.Object.Keys.PublicKey));
        Assert.NotEqual(0, reciviedPacket.Rand1.Length);
        Assert.NotEqual(0, reciviedPacket.Rand2.Length);

        AdnlConfirmChannel confirmChannel = Assert.IsType<AdnlConfirmChannel>(reciviedPacket.Messages[0]);
        Assert.NotEqual(UdpServer.Object.Keys.PublicKey.Key, confirmChannel.Key);
        Assert.Equal(channelKeys.PublicKey.Key, confirmChannel.PeerKey);
        Assert.NotEqual(0, confirmChannel.Date);
        Assert.True(confirmChannel.Date <= (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.True(confirmChannel.Date >= UdpServer.Object.StartTime);

        AdnlAnswer answer = Assert.IsType<AdnlAnswer>(reciviedPacket.Messages[1]);
        Assert.NotEqual(queryData, answer.Data.Value);
        Assert.Equal(queryId, answer.QueryId);

        Assert.NotNull(clientMock.Object.Channel);
        Assert.NotEqual(UdpServer.Object.Keys.PublicKey.Key, clientMock.Object.Channel.OurChannelKey);
        Assert.NotEqual(channelKeys.PublicKey.Key, clientMock.Object.Channel.OurChannelKey);
        Assert.Equal(channelKeys.PublicKey.Key, clientMock.Object.Channel.PeerChannelKey);
        Assert.Equal(0, clientMock.Object.QueryManager.Count);
        Assert.Equal(1, UdpServer.Object.Clients.ChannelCount);
        Assert.True(UdpServer.Object.Clients.TryGetByChannel(
            clientMock.Object.Channel.DecryptKey.GetHash(),
            out AdnlUdpClient<AdnlUdpClientMock>? client
        ));
        Assert.Equal(clientMock.Object, client);

        UdpServer.Verify(x => x.ClientFactory(RemotePeer.Node, RemotePeer.EndPoint, AdnlClientType.Incoming));
        clientMock.Protected().Verify("HandleQuery", Times.Once(), queryData);
    }
}