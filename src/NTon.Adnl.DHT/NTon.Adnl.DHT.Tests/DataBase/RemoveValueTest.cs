using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.DataBase;

public class RemoveValueTest : DataBaseTest
{
    [Fact]
    public void RemoveValueByKeyHash()
    {
        Assert.True(DhtServer.DataBase.TryGetValue(SelfNodeKey, out DhtValue? value));
        Assert.True(DhtServer.DataBase.RemoveValue(SelfNodeKey.GetHash(), out _));
        Assert.Empty(DhtServer.DataBase.Values);
        Driver.Verify(x => x.RemoveValue(value));
    }

    [Fact]
    public void RemoveValueByKey()
    {
        Assert.True(DhtServer.DataBase.TryGetValue(SelfNodeKey, out DhtValue? value));
        Assert.True(DhtServer.DataBase.RemoveValue(SelfNodeKey, out _));
        Assert.Empty(DhtServer.DataBase.Values);
        Driver.Verify(x => x.RemoveValue(value));
    }

    [Fact]
    public async Task RemoveAfterExpiration()
    {
        AdnlEd25519KeyPair keys = new();
        DhtValue value = DhtValue.CreateSigned(
            keys,
            ByteArray.Empty,
            1,
            DhtKey.NameAddress
        );

        Assert.False(value.IsExpired);
        Assert.True(DhtServer.DataBase.Store(value));
        Assert.Equal(2, DhtServer.DataBase.Values.Count);
        Driver.Verify(x => x.AddValue(value));

        await Task.Delay(2000, TestContext.Current.CancellationToken);

        Assert.True(value.IsExpired);
        Assert.False(DhtServer.DataBase.TryGetValue(value.KeyDescription.Key, out DhtValue? storedValue));
        Assert.Single(DhtServer.DataBase.Values);
        Assert.Null(storedValue);
        Driver.Verify(x => x.RemoveValue(value));
    }
}