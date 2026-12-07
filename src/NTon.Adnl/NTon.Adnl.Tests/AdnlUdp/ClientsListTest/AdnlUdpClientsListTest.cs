using System.Buffers.Binary;
using System.Net;
using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.AdnlUdp;

public class AdnlUdpClientsListTest
{
    private static readonly Hash[] ClientKeys =
    [
        Hash.FromHex("15DCDD66493CC80A529C3926F7AB9C9D5DE59BF64D4A9FF0BCB4357C4DFA7B92"),
        Hash.FromHex("15E142A0140B0AA940BF9026FDC4D82909A9EA5026CECAD0BE212614F1FA7F5C"),
        Hash.FromHex("1D58DC3635006E1856DFCE025F30EF7CFD43994F52E6C0648F8AE043AC4FD238"),
        Hash.FromHex("5DCC566CB9A2A4B9408B7E36D1226DCEB36B6BE586A2583CAE540979638C600E"),
        Hash.FromHex("81C70B7CBB69C2725A7DBC69B2DFFFA84C5966BA4B4908F0DD4926BBCC8AD083"),
        Hash.FromHex("944365CBB5F6AA8F6EB4E4646C3AB209B159E4E30F652FD63B2488EDAE40A618"),
        Hash.FromHex("B5F568D3240D29422D54993B7113980B1BED27995D98034ACC37E5AFBF3AA6C4"),
        Hash.FromHex("F28B1152E58A9782CAB8357714EC3B6C658147CFF5E92D666FE4C51A3F4529C2"),
        Hash.FromHex("F8AC8D2319BF9301F101BE1C53AF865C74DD602ED8DDEADDA2602854AEB735C9"),
        Hash.FromHex("FCA0DB1476750A23019534533077C98D442A23B895CE1BCF47491B731152D2CB"),
    ];
    private static readonly PubED25519 PublicKey = new() { Key = Hash.CreateRandom() };
    private static readonly IPEndPoint RemoteEndPoint = new(IPAddress.Loopback, 0);

    private static readonly AdnlNode AdnlNode = new()
    {
        Id = PublicKey,
        AddressList = new() { Addresses = [new UdpAddress(RemoteEndPoint)] }
    };

    private static readonly Hash ChannelKey = Hash.CreateRandom();
    private static readonly AdnlUdpServerConfig Config = new();
    private static readonly Mock<AdnlUdpServer<AdnlUdpClientMock>> Server = new(Config, null!) { CallBase = true };
    private readonly AdnlUdpClientsList<AdnlUdpClientMock> _clients;

    public AdnlUdpClientsListTest()
    {
        _clients = new(ClientFactory);

        Assert.Empty(_clients);
        Assert.Equal(0, _clients.ChannelCount);
    }

    [Fact]
    public void GetOrAddOutgoingClient()
    {
        AdnlUdpClientMock client = _clients.GetOrAdd(AdnlNode, RemoteEndPoint);

        Assert.Equal(AdnlNode, client.Node);
        Assert.Equal(RemoteEndPoint, client.RemoteEndPoint);
        Assert.Equal(AdnlClientType.Outgoing, client.Type);
        AssertAddedClient(client);

        // duplicate is not created
        Assert.Equal(client, _clients.GetOrAdd(AdnlNode, RemoteEndPoint));
        Assert.Single(_clients);
        Assert.Equal(0, _clients.ChannelCount);
    }

    [Fact]
    public void GetOrAddIncomingClient()
    {
        AdnlUdpClientMock client = _clients.GetOrAdd(PublicKey, RemoteEndPoint, AdnlNode.AddressList);

        Assert.Equal(AdnlNode, client.Node);
        Assert.Equal(RemoteEndPoint, client.RemoteEndPoint);
        Assert.Equal(AdnlClientType.Incoming, client.Type);
        AssertAddedClient(client);

        // duplicate is not created
        Assert.Equal(client, _clients.GetOrAdd(PublicKey, RemoteEndPoint, AdnlNode.AddressList));
        Assert.Single(_clients);
        Assert.Equal(0, _clients.ChannelCount);
    }

    [Fact]
    public void TryRemoveClient()
    {
        GetOrAddOutgoingClient();
        TryAddChannel();

        Assert.Single(_clients);
        Assert.Equal(1, _clients.ChannelCount);
        Assert.True(_clients.TryGetValue(PublicKey.GetHash(), out AdnlUdpClientMock? outClient));
        Assert.NotNull(outClient);

        Assert.True(_clients.TryRemoveClient(outClient));

        // client is not exist already
        Assert.False(_clients.TryRemoveClient(outClient));

        Assert.Empty(_clients);
        Assert.Equal(1, _clients.ChannelCount); // client's channel is not removed
        Assert.False(_clients.TryGetValue(PublicKey.GetHash(), out outClient));
        Assert.Null(outClient);
        Assert.Throws<ArgumentOutOfRangeException>(() => _clients.GetKeyAtIndex(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => _clients.GetClientAtIndex(0));
    }

    [Fact]
    public void TryAddChannel()
    {
        AdnlUdpClientMock client = _clients.GetOrAdd(AdnlNode, RemoteEndPoint);

        Assert.True(_clients.TryAddChannel(ChannelKey, client));

        // duplicate is not created
        Assert.False(_clients.TryAddChannel(ChannelKey, client));

        Assert.Equal(1, _clients.ChannelCount);
        Assert.True(_clients.TryGetByChannel(ChannelKey, out AdnlUdpClient<AdnlUdpClientMock>? outClient));
        Assert.Equal(client, outClient);
    }

    [Fact]
    public void TryRemoveChannel()
    {
        TryAddChannel();

        Assert.True(_clients.TryRemoveChannel(ChannelKey));

        // channel is not exist already
        Assert.False(_clients.TryRemoveChannel(ChannelKey));

        Assert.Equal(0, _clients.ChannelCount);
        Assert.False(_clients.TryGetByChannel(ChannelKey, out AdnlUdpClient<AdnlUdpClientMock>? outClient));
        Assert.Null(outClient);
    }

    [Fact]
    public void TryUpdateChannel()
    {
        TryAddChannel();
        Hash newChannelKey = Hash.CreateRandom();

        Assert.True(_clients.TryUpdateChannel(ChannelKey, newChannelKey));

        // previos channel is not exist already
        Assert.False(_clients.TryRemoveChannel(ChannelKey));

        Assert.Equal(1, _clients.ChannelCount);
        Assert.False(_clients.TryGetByChannel(ChannelKey, out _));
        Assert.True(_clients.TryGetByChannel(newChannelKey, out AdnlUdpClient<AdnlUdpClientMock>? outClient));
        Assert.NotNull(outClient);
    }

    [Fact]
    public void ClientsSortOrder()
    {
        CreateClients();

        for (int i = 0; i < ClientKeys.Length; i++)
            Assert.Equal(ClientKeys[i], _clients.GetKeyAtIndex(i));
    }

    [Fact]
    public void GetNearestNodes()
    {
        Hash key = Hash.FromHex("4A830FFF249F748D5EB8C6C9225B17D7C842157419958CC4A6A73F9F1B42C6CD");
        int maxCount = 6;
        Hash[] compare =
        [
            ClientKeys[3],
            ClientKeys[2],
            ClientKeys[0],
            ClientKeys[1],
            ClientKeys[8],
            ClientKeys[9]
        ];

        CreateClients();

        List<Hash> nearestNodes = _clients.GetNearestNodes(key, maxCount, x => x.Node.Id.GetHash());

        Assert.Equal(maxCount, nearestNodes.Count);
        Assert.True(compare.SequenceEqual(nearestNodes));
    }

    private void AssertAddedClient(AdnlUdpClientMock client)
    {
        Hash clientKey = client.Node.Id.GetHash();
        Hash unknownClientKey = Hash.CreateRandom();

        Assert.Single(_clients);
        Assert.Equal(0, _clients.ChannelCount);
        Assert.True(_clients.ContainsKey(clientKey));
        Assert.False(_clients.ContainsKey(unknownClientKey));

        // try get by known key
        Assert.True(_clients.TryGetValue(clientKey, out var outClient));
        Assert.Equal(client, outClient);

        // try get by known short ID
        Assert.True(_clients.TryGetByIdShort(new() { Id = clientKey }, out outClient));
        Assert.Equal(client, outClient);

        // try get by unknown key
        Assert.False(_clients.TryGetValue(unknownClientKey, out outClient));
        Assert.Null(outClient);

        // try get by unknown short ID
        Assert.False(_clients.TryGetByIdShort(new() { Id = unknownClientKey }, out outClient));
        Assert.Null(outClient);

        // channel is not exist
        Assert.False(_clients.TryGetByChannel(clientKey, out var outChannelClient));
        Assert.Null(outChannelClient);

        // try get client by index
        Assert.Equal(clientKey, _clients.GetKeyAtIndex(0));
        Assert.Equal(client, _clients.GetClientAtIndex(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => _clients.GetKeyAtIndex(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _clients.GetClientAtIndex(1));
    }

    private AdnlUdpClientMock ClientFactory(IAdnlNode peerNode, IPEndPoint remoteEndPoint, AdnlClientType clientType)
    {
        return new(Server.Object, peerNode, remoteEndPoint, clientType);
    }

    private void CreateClients()
    {
        for (int i = 0; i < ClientKeys.Length; i++)
        {
            IPEndPoint remoteEndPoint = new(
                IPAddress.Loopback,
                RandomNumberGenerator.GetInt32(IPEndPoint.MinPort, IPEndPoint.MaxPort)
            );
            AdnlNode adnlNode = new()
            {
                Id = GetPublicKey(i),
                AddressList = new() { Addresses = [new UdpAddress(remoteEndPoint)] }
            };

            _clients.GetOrAdd(adnlNode, remoteEndPoint);
        }

        Assert.Equal(ClientKeys.Length, _clients.Count);
    }

    protected static PubED25519 GetPublicKey(int index)
    {
        byte[] publicKey = new byte[Hash.BytesSize];
        BinaryPrimitives.WriteInt32BigEndian(publicKey, index);

        return new() { Key = new Hash(publicKey, false) };
    }
}