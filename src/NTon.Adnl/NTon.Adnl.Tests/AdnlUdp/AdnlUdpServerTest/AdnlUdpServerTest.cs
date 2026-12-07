using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.TL;
using NTon.Utils;

namespace NTon.Adnl.Tests.AdnlUdp;

public class AdnlUdpServerTest : AdnlUdpBaseTest
{
    [Fact]
    public async Task SkipDoubleStart()
    {
        Assert.False(await UdpServer.Object.Start());
        UdpServer.Verify(x => x.Start());
    }

    [Fact]
    public void NodeInfo()
    {
        AdnlNode serverNode = UdpServer.Object.AdnlNode;

        Assert.Equal(UdpServer.Object.Keys.PublicKey, serverNode.Id);
        Assert.Equal(UdpServer.Object.StartTime, serverNode.AddressList.Version);
        Assert.Equal(UdpServer.Object.StartTime, serverNode.AddressList.ReinitDate);
    }

    [Fact]
    public async Task RootPacketNotEnoughData()
    {
        byte[] buffer = new byte[Hash.BytesSize + RootChannel.MinDeserializeDataSize - 1];
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"The data is too short to deserialize a {nameof(PacketContents)}. " +
            $"{RootChannel.MinDeserializeDataSize} bytes needed. " +
            $"{RootChannel.MinDeserializeDataSize - 1} bytes available."
        );

        UdpServer.Object.Keys.PublicKey.GetHash().AsSpan().CopyTo(buffer);
        RandomNumberGenerator.Fill(buffer.AsSpan(Hash.BytesSize));

        await SendData(buffer);
        await assertTask;
    }

    [Fact]
    public async Task RootPacketInvalidChecksum()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Invalid checksum of a root {nameof(PacketContents)} data."
        );

        byte[] data = new byte[Hash.BytesSize + RootChannel.MinDeserializeDataSize];
        UdpServer.Object.Keys.PublicKey.GetHash().AsSpan().CopyTo(data);
        RandomNumberGenerator.Fill(data.AsSpan(Hash.BytesSize));

        await SendData(data);
        await assertTask;
    }

    [Fact]
    public async Task ChannelPacketInvalidChecksum()
    {
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"Invalid checksum of a channel {nameof(PacketContents)} data."
        );

        AdnlUdpClientMock client = UdpServer.Object.GetOrAddClient(RemotePeer.Node);
        client.HandleMessage(new AdnlCreateChannel
        {
            Key = Hash.CreateRandom(),
            Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        });

        Assert.NotNull(client.Channel);

        byte[] data = new byte[ClientChannel.PacketHeaderSize + PacketContents.MinPayloadSize];
        client.Channel.DecryptKey.GetHash().AsSpan().CopyTo(data);
        RandomNumberGenerator.Fill(data.AsSpan(Hash.BytesSize));

        await SendData(data);
        await assertTask;

        UdpServer.Verify(x => x.ClientFactory(It.IsAny<IAdnlNode>(), RemotePeer.EndPoint, AdnlClientType.Outgoing));
    }

    [Fact]
    public async Task UnknownRecipient()
    {
        Hash recipientId = Hash.CreateRandom();
        Task assertTask = TestLoggerFactory.Default.AssertLog(
            $"An incoming UDP packet with unknown recipient " +
            $"'{recipientId.ToString(BytesEncoding.Base64)}' was dropped."
        );

        byte[] data = new byte[Hash.BytesSize + RootChannel.MinDeserializeDataSize];
        recipientId.AsSpan().CopyTo(data);
        RandomNumberGenerator.Fill(data.AsSpan(Hash.BytesSize));

        await SendData(data);
        await assertTask;

        Assert.Empty(UdpServer.Object.Clients);
    }
}