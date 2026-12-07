using System.Diagnostics.CodeAnalysis;
using Moq;
using Moq.Protected;
using NTon.Adnl.Connections;
using NTon.Adnl.TL;

namespace NTon.Adnl.Tests.AdnlUdp;

public class AdnlUdpClientTest : AdnlUdpBaseTest
{
    [NotNull]
    private readonly Mock<AdnlUdpClientMock>? _clientMock;
    private readonly AdnlUdpClientMock _client;
    public AdnlUdpClientTest()
    {
        _client = UdpServer.Object.GetOrAddClient(RemotePeer.Node);
        Assert.True(ClientMocks.TryGetValue(RemotePeer.Node.Id.GetHash(), out _clientMock));

        UdpServer.Verify(x => x.ClientFactory(
            RemotePeer.Node,
            RemotePeer.EndPoint,
            AdnlClientType.Outgoing
        ));
    }

    [Fact]
    public Task DisposeWithoutChannel()
    {
        Assert.Null(_client.Channel);
        Assert.Single(UdpServer.Object.Clients);
        Assert.Equal(0, UdpServer.Object.Clients.ChannelCount);

        Task<AdnlNop> queryTask = _client.ExecuteQuery<AdnlNop>(
            AdnlNop.Instance,
            cancellationToken: TestContext.Current.CancellationToken
        );
        _client.Dispose();

        return AssertDisposeClient(queryTask);
    }

    [Fact]
    public async Task DisposeWithChannel()
    {
        await CreateChannel();

        Task<AdnlNop> queryTask = _client.ExecuteQuery<AdnlNop>(
            AdnlNop.Instance,
            cancellationToken: TestContext.Current.CancellationToken
        );
        _client.Dispose();

        await AssertDisposeClient(queryTask);
    }

    [Fact]
    public async Task SendMessageInChannel()
    {
        await CreateChannel();
        await _client.SendMessage(AdnlNop.Instance, TestContext.Current.CancellationToken);
        PacketContents packet = await RemotePeer.ReceiveChannelPacket();

        Assert.NotNull(packet.Message);
        Assert.Equal(AdnlNop.Instance, packet.Message);

        _clientMock.Verify(x => x.SendMessage(AdnlNop.Instance, It.IsAny<CancellationToken>()));
    }
    private async Task CreateChannel()
    {
        await RequestChannel();

        Assert.NotNull(_client.Channel);
        Assert.Single(UdpServer.Object.Clients);
        Assert.Equal(1, UdpServer.Object.Clients.ChannelCount);
    }
    private async Task AssertDisposeClient<T>(Task<T> queryTask)
        where T : IDeserializableTLSchema
    {
        AdnlException ex = await Assert.ThrowsAsync<AdnlException>(() => queryTask);
        Assert.Equal("The connection was closed.", ex.Message);
        Assert.Equal(0, _client.QueryManager.Count);
        Assert.Empty(UdpServer.Object.Clients);
        Assert.Equal(0, UdpServer.Object.Clients.ChannelCount);

        _clientMock.Verify(x => x.ExecuteQuery<T>(
            It.IsAny<ITLSchema>(),
            It.IsAny<Hash>(),
            It.IsAny<CancellationToken>()
        ));
        _clientMock.Verify(x => x.SendMessage(It.IsAny<ITLSchema>(), It.IsAny<CancellationToken>()));
        _clientMock.Protected().Verify("RaiseDisconnect", Times.Once(), ItExpr.IsNull<Exception>());
        _clientMock.Protected().Verify("Dispose", Times.Once(), true, true);
        _clientMock.Protected().VerifySet<bool>("IsConnected", Times.Once(), false);
    }
}