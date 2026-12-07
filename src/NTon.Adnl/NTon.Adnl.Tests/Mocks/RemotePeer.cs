using System.Net;
using System.Net.Sockets;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests;

public class RemotePeer : IDisposable
{
    public AdnlEd25519KeyPair Keys { get; } = new();
    public AdnlNode Node { get; }
    public IPEndPoint EndPoint { get; }
    public UdpClient Client { get; }

    private readonly AdnlUdpServer<AdnlUdpClientMock> _server;
    private readonly RootChannel _rootChannel;
    private ClientChannel? _clientChannel;
    private bool _isDisposed;
    public RemotePeer(AdnlUdpServer<AdnlUdpClientMock> server)
    {
        _server = server;
        _rootChannel = new(Keys, Keys.PublicKey);

        Client = new(new IPEndPoint(IPAddress.Loopback, 0));
        EndPoint = (IPEndPoint)Client.Client.LocalEndPoint!;
        Node = new()
        {
            Id = Keys.PublicKey,
            AddressList = new()
            {
                Addresses = [new UdpAddress(EndPoint)],
                Version = 1,
                ReinitDate = 2
            }
        };
    }
    public Task SendRootPacket(
        PacketContents packet,
        PubED25519 destinationPeer,
        IPEndPoint destinationEndPoint
    )
    {
        RootChannel remoteRootChannel = new(Keys, destinationPeer);
        int bufferSize = remoteRootChannel.GetBufferSize(packet);
        byte[] buffer = new byte[bufferSize];

        remoteRootChannel.SerializePacket(buffer, packet);

        return SendTo(buffer, destinationEndPoint);
    }
    public async Task SendTo(byte[] data, IPEndPoint remoteEndPoint)
    {
        await Client.SendAsync(data, remoteEndPoint).ConfigureAwait(false);
    }
    public async Task<PacketContents> ReceiveRootPacket()
    {
        UdpReceiveResult data = await Client.ReceiveAsync();

        return DeserializePacket(_rootChannel, data);
    }
    public async Task RequestChannel(PubED25519 destinationPeer, IPEndPoint destinationEndPoint)
    {
        AdnlEd25519KeyPair channelKeys = new();
        PacketContents packet = new PacketContents
        {
            From = Node.Id,
            Message = new AdnlCreateChannel
            {
                Key = channelKeys.PublicKey.Key,
                Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            },
            Addresses = Node.AddressList,
            SeqNo = 1,
            ConfirmSeqNo = 0
        }.GenerateRand().Sign(Keys);

        await SendRootPacket(packet, destinationPeer, destinationEndPoint);
        packet = await ReceiveRootPacket();

        Assert.NotNull(packet.Message);
        AdnlConfirmChannel confirmChannel = Assert.IsType<AdnlConfirmChannel>(packet.Message);

        _clientChannel = new(Keys.PublicKey, destinationPeer, channelKeys, confirmChannel.Key);
    }
    public async Task<PacketContents> ReceiveChannelPacket()
    {
        if (_clientChannel is null)
            throw new Exception("Remote peer channel is not created.");

        UdpReceiveResult data = await Client.ReceiveAsync();

        return DeserializePacket(_clientChannel, data);
    }
    private static PacketContents DeserializePacket(AdnlUdpChannel channel, UdpReceiveResult data)
    {
        Hash recipientId = new(data.Buffer.AsMemory(0, Hash.BytesSize));

        if (!channel.GetChannelKey().Equals(recipientId))
            throw new AdnlException("Wrong recipient.");

        return channel.DeserializePacket(data.Buffer);
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            Client.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}