namespace NTon.Adnl.Overlay.Tests;

/*public abstract class ShardOverlayBaseTest : IDisposable
{
    protected static PubOverlay OverlayId { get; } = new() { Name = Hash.CreateRandom() };
    protected ShardOverlayConfig Config { get; } = new();
    protected Mock<IDhtServer> DhtServer { get; } = new();
    protected Mock<IOverlayPrivacyRules> PrivacyRules { get; } = new();
    protected ShardOverlayMock Overlay { get; }

    private bool _isDisposed;
    protected ShardOverlayBaseTest()
    {
        PrivacyRules
            .Setup(x => x.CheckBroadcast(It.IsAny<IOverlayBroadcast>(), It.IsAny<PubOverlay>()))
            .Returns(BroadcastCheckResult.Allowed);

        Overlay = new(OverlayId, Config with
        {
            PropagateHimself = false,
        }, DhtServer.Object);
        Overlay.PrivacyRules = PrivacyRules.Object;

        List<OverlayNodeV1> nodes = new([Overlay.NodeV1]);
        DhtServer.Verify(x => x.StoreAddress(Overlay.Keys, Overlay.AdnlNode.AddressList, DhtValue.MaxTTL, false));
        DhtServer.Verify(x => x.StoreOverlayNodes(nodes, Overlay.OverlayId, It.IsAny<bool>()));
    }
    protected void CreateClient(AdnlEd25519KeyPair clientKeys)
    {
        AdnlNode node = new()
        {
            Id = clientKeys.PublicKey,
            AddressList = new AddressList()
            {
                Addresses = [
                    new UdpAddress(IPAddress.Loopback, RandomNumberGenerator.GetInt32(0, 65535))
                ]
            }
        };
        Overlay.GetOrAddClient(node);
    }
    protected void CreateClients(int count)
    {
        for (int i = 0; i < count; i++)
        {
            AdnlEd25519KeyPair clientKeys = GetKeys(i);
            CreateClient(clientKeys);
            clientKeys.Dispose();
        }
    }
    protected static AdnlEd25519KeyPair GetKeys(int index)
    {
        byte[] privateKey = new byte[Hash.BytesSize];
        BinaryPrimitives.WriteInt32BigEndian(privateKey, index);

        return new(privateKey);
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            Overlay.Dispose();
            DhtServer.VerifyNoOtherCalls();
            PrivacyRules.VerifyNoOtherCalls();
        }
    }
}*/