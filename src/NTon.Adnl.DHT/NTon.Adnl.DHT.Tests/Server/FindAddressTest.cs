using Moq;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;
using NTon.Utils;

namespace NTon.Adnl.DHT.Tests.Server;

public class FindAddressTest : AdnlDhtBaseTest
{
    public FindAddressTest() => CreateClients(DhtConfigGlobal.MaxK);

    [Fact]
    public async Task FindAdnlAddressByPublicKey()
    {
        SetupFindValueResponse(DhtServer.DataBase.Values.First());

        AdnlNode adnlNode = await DhtServer.FindAdnlAddress(
            DhtServer.DhtNode.Id,
            new() { K = 1 },
            TestContext.Current.CancellationToken
        );
        Assert.Equal(DhtServer.AdnlNode, adnlNode);
    }

    [Fact]
    public async Task FindAdnlAddressByPublicKeyHash()
    {
        SetupFindValueResponse(DhtServer.DataBase.Values.First());

        AdnlNode adnlNode = await DhtServer.FindAdnlAddress(
            DhtServer.DhtNode.Id.GetHash(),
            new() { K = 1 },
            TestContext.Current.CancellationToken
        );
        Assert.Equal(DhtServer.AdnlNode, adnlNode);
    }

    [Fact]
    public async Task AdnlAddressNotFound()
    {
        SetupFindNotValueResponse(SelfNodeKey.GetHash());

        DhtException ex = await Assert.ThrowsAsync<DhtException>(
            () => DhtServer.FindAdnlAddress(
                DhtServer.DhtNode.Id.GetHash(),
                new() { K = 1 },
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal(
            $"Value '{SelfNodeKey.GetHash().ToString(BytesEncoding.Base64)}' not found.",
            ex.Message
        );
    }
    protected override ValueTask DisposeAsyncCore()
    {
        DhtServerMock.Verify(x => x.InternalFindAsync(
            SelfNodeKey.GetHash(),
            new() { K = 1 },
            DhtUpdateRuleSignature.Instance,
            It.IsAny<CancellationToken>()
        ));

        return base.DisposeAsyncCore();
    }
}