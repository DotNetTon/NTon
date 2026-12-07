using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.Server;

public class InitTest : AdnlDhtBaseTest
{
    [Fact]
    public void SetupDhtNode()
    {
        Assert.Equal(DhtServer.AdnlNode.Id, DhtServer.DhtNode.Id);
        Assert.Equal(DhtServer.AdnlNode.AddressList, DhtServer.DhtNode.AddressList);
        Assert.Equal(DhtServer.AdnlNode.AddressList.Version, DhtServer.DhtNode.Version);
        Assert.True(DhtServer.DhtNode.VerifySign());
        Assert.True(DhtServer.DataBase.TryGetValue(SelfNodeKey.GetHash(), out DhtValue? value));
        AssertSelfNodeInfo(value);
    }
}