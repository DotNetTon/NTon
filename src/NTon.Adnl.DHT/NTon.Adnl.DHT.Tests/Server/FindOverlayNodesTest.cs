using Moq;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Utils;

namespace NTon.Adnl.DHT.Tests.Server;

public class FindOverlayNodesTest : AdnlDhtBaseTest
{
    private static readonly PubOverlay OverlayId = new()
    {
        Name = Hash.CreateRandom()
    };
    private static readonly DhtKey OverlayIdKey = new()
    {
        Id = OverlayId.GetHash(),
        Name = DhtKey.NameNodes
    };
    private static readonly AdnlEd25519KeyPair OverlayNodeKeys = new();
    private static readonly DhtValue OverlayDhtValue;
    static FindOverlayNodesTest()
    {
        DhtKeyDescription keyDescription = new()
        {
            Id = OverlayId,
            Key = new()
            {
                Id = OverlayId.GetHash(),
                Name = DhtKey.NameNodes
            },
            UpdateRule = DhtUpdateRuleOverlayNodes.Instance
        };
        OverlayNodeV1 overlayNode = new()
        {
            Id = OverlayNodeKeys.PublicKey,
            Overlay = OverlayId.GetHash(),
            Version = 1
        };
        overlayNode.Sign(OverlayNodeKeys);
        OverlayNodesV1 nodes = new([overlayNode]);

        OverlayDhtValue = new(keyDescription, nodes, DhtValue.MaxTTL);
    }
    public FindOverlayNodesTest() => CreateClients(DhtConfigGlobal.MaxK);

    [Fact]
    public async Task FindOverlayNodesByOverlayId()
    {
        SetupFindValueResponse(OverlayDhtValue);

        await DhtServer.FindOverlayNodes(OverlayId, new() { K = 1 }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task FindOverlayNodesByPublicKey()
    {
        SetupFindValueResponse(OverlayDhtValue);

        await DhtServer.FindOverlayNodes(OverlayId, new() { K = 1 }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task OverlayNodesNotFound()
    {
        SetupFindNotValueResponse(OverlayIdKey.GetHash());

        DhtException ex = await Assert.ThrowsAsync<DhtException>(
            () => DhtServer.FindOverlayNodes(OverlayId, new() { K = 1 }, TestContext.Current.CancellationToken)
        );
        Assert.Equal(
            $"Value '{OverlayIdKey.GetHash().ToString(BytesEncoding.Base64)}' not found.",
            ex.Message
        );
    }
    protected override ValueTask DisposeAsyncCore()
    {
        DhtServerMock.Verify(x => x.InternalFindAsync(
            OverlayIdKey.GetHash(),
            new() { K = 1 },
            DhtUpdateRuleOverlayNodes.Instance,
            It.IsAny<CancellationToken>()
        ));

        return base.DisposeAsyncCore();
    }
}