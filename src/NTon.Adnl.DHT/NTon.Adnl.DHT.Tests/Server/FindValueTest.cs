using Moq;
using NTon.Adnl.DHT.TL;
using NTon.Utils;

namespace NTon.Adnl.DHT.Tests.Server;

public class FindValueTest : AdnlDhtBaseTest
{
    public FindValueTest() => CreateClients(DhtConfigGlobal.MaxA);

    [Fact]
    public async Task FindValueByKey()
    {
        SetupFindValueResponse(DhtServer.DataBase.Values.First());

        DhtValue value = await DhtServer.FindValue(SelfNodeKey, new() { K = 1 }, TestContext.Current.CancellationToken);
        AssertSelfNodeInfo(value);
    }

    [Fact]
    public async Task ValueByKeyNotFound()
    {
        SetupFindNotValueResponse(SelfNodeKey.GetHash());

        DhtException ex = await Assert.ThrowsAsync<DhtException>(
            () => DhtServer.FindValue(SelfNodeKey, new() { K = 1 }, TestContext.Current.CancellationToken)
        );
        Assert.Equal(
            $"Value '{SelfNodeKey.GetHash().ToString(BytesEncoding.Base64)}' not found.",
            ex.Message
        );
    }

    [Fact]
    public async Task FindValueByHash()
    {
        SetupFindValueResponse(DhtServer.DataBase.Values.First());

        DhtValue value = await DhtServer.FindValue(
            SelfNodeKey.GetHash(),
            new() { K = 1 },
            TestContext.Current.CancellationToken
        );
        AssertSelfNodeInfo(value);
    }
    protected override ValueTask DisposeAsyncCore()
    {
        DhtServerMock.Verify(x => x.InternalFindAsync(
            SelfNodeKey.GetHash(),
            new() { K = 1 },
            null,
            It.IsAny<CancellationToken>()
        ));

        return base.DisposeAsyncCore();
    }
}