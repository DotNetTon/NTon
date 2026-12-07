namespace NTon.Adnl.Overlay.Tests;

/*public class ShardOverlayTest : ShardOverlayBaseTest
{
    [Fact]
    public async Task Start()
    {
        Assert.True(await Overlay.Start());

        Assert.Equal(Overlay.AdnlNode.Id, Overlay.NodeV1.Id);
        Assert.Equal(OverlayId.GetHash(), Overlay.NodeV1.Overlay);
        Assert.NotEqual(0, Overlay.NodeV1.Version);
        Assert.True(Overlay.NodeV1.VerifySign());

        Assert.Equal(Overlay.AdnlNode.Id, Overlay.NodeV2.Id);
        Assert.Equal(OverlayId.GetHash(), Overlay.NodeV2.Overlay);
        Assert.NotEqual(0, Overlay.NodeV2.Version);
        Assert.Equal(0, Overlay.NodeV2.Flags);
        Assert.IsType<EmptyMemberCertificate>(Overlay.NodeV2.Certificate);
        Assert.True(Overlay.NodeV2.VerifySign());

        List<OverlayNodeV1> nodes = new([Overlay.NodeV1]);
        DhtServer.Verify(x => x.StoreAddress(Overlay.Keys, Overlay.AdnlNode.AddressList, DhtValue.MaxTTL, false));
        DhtServer.Verify(x => x.StoreOverlayNodes(nodes, Overlay.OverlayId, It.IsAny<bool>()));
    }

    [Theory]
    [InlineData(3, 5)]
    [InlineData(30, 9)]
    [InlineData(60, 11)]
    [InlineData(100, 13)]
    public void Fanout(int totalPeers, int fanout)
    {
        CreateClients(totalPeers);

        Assert.Equal(fanout, Overlay.GetBroadcastFanout());
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(10)]
    public void GetNeighbors(int totalPeers)
    {
        CreateClients(totalPeers);
        Assert.Equal(totalPeers, Overlay.Clients.Count);

        OverlayPeerMock[] neighbors = new OverlayPeerMock[5];
        int randomIndex = RandomNumberGenerator.GetInt32(0, totalPeers);
        IPublicKey excludePublicKey = Overlay.Clients.GetClientAtIndex(randomIndex).PublicKey;
        int neighborsCount = int.Min(totalPeers - 1, neighbors.Length);

        Assert.Equal(neighborsCount, Overlay.GetNeighbors(neighbors, excludePublicKey));

        for (int i = 0; i < neighborsCount; i++)
        {
            Assert.NotNull(neighbors[i]);
            Assert.NotEqual(excludePublicKey, neighbors[i].PublicKey);
        }

        for (int i = totalPeers; i < neighbors.Length; i++)
            Assert.Null(neighbors[i]);
    }
}*/