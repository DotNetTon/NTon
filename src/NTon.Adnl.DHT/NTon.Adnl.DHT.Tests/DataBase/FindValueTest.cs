using Moq;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;

namespace NTon.Adnl.DHT.Tests.DataBase;

public class FindValueTest : DataBaseTest
{
    private static readonly AdnlEd25519KeyPair Keys = new();
    private readonly DhtValue _dhtValue = DhtValue.CreateSigned(
        Keys,
        ByteArray.Empty,
        DhtValue.MaxTTL,
        DhtKey.NameAddress
    );

    [Fact]
    public void TryGetValueByKeyHash()
    {
        Assert.True(DhtServer.DataBase.TryGetValue(SelfNodeKey.GetHash(), out _));
        Assert.Single(DhtServer.DataBase.Values);
    }

    [Fact]
    public void TryGetValueByKey()
    {
        Assert.True(DhtServer.DataBase.TryGetValue(SelfNodeKey, out _));
        Assert.Single(DhtServer.DataBase.Values);
    }

    [Fact]
    public async Task FindAdnlAddressByPublicKey()
    {
        AdnlNode adnlNode = await DhtServer.FindAdnlAddress(
            DhtServer.DhtNode.Id,
            new() { UseDataBase = true },
            TestContext.Current.CancellationToken
        );

        Assert.Equal(DhtServer.AdnlNode, adnlNode);
        DhtServerMock.Verify(x => x.InternalFindAsync(
            SelfNodeKey.GetHash(),
            It.IsAny<FindValueParams>(),
            It.IsAny<IDhtUpdateRule>(),
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task FindAdnlAddressByPublicKeyHash()
    {
        AdnlNode adnlNode = await DhtServer.FindAdnlAddress(
            DhtServer.DhtNode.Id.GetHash(),
            new() { UseDataBase = true },
            TestContext.Current.CancellationToken
        );

        Assert.Equal(DhtServer.AdnlNode, adnlNode);
        DhtServerMock.Verify(x => x.InternalFindAsync(
            SelfNodeKey.GetHash(),
            It.IsAny<FindValueParams>(),
            It.IsAny<IDhtUpdateRule>(),
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task FindValueByKey()
    {
        DhtValue value = await DhtServer.FindValue(
            SelfNodeKey,
            new() { UseDataBase = true },
            TestContext.Current.CancellationToken
        );

        AssertSelfNodeInfo(value);
        DhtServerMock.Verify(x => x.InternalFindAsync(
            SelfNodeKey.GetHash(),
            It.IsAny<FindValueParams>(),
            It.IsAny<IDhtUpdateRule>(),
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task FindValueByHash()
    {
        DhtValue value = await DhtServer.FindValue(
            SelfNodeKey.GetHash(),
            new() { UseDataBase = true },
            TestContext.Current.CancellationToken
        );

        AssertSelfNodeInfo(value);
        DhtServerMock.Verify(x => x.InternalFindAsync(
            SelfNodeKey.GetHash(),
            It.IsAny<FindValueParams>(),
            It.IsAny<IDhtUpdateRule>(),
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task StoreFoundValue()
    {
        _dhtValue.Sign(Keys);
        CreateClients(1);
        _ = SetResponseToAllClients(new DhtValueFound
        {
            Value = _dhtValue
        });

        Hash valueKeyHash = _dhtValue.KeyDescription.Key.GetHash();
        int k = 1;
        DhtValue value = await DhtServer.FindValue(valueKeyHash, new()
        {
            K = k,
            UseDataBase = true
        }, TestContext.Current.CancellationToken);

        Assert.True(DhtServer.DataBase.TryGetValue(valueKeyHash, out DhtValue? storedValue));
        Assert.Equal(_dhtValue, storedValue);
        Assert.Equal(_dhtValue, value);
        DhtServerMock.Verify(x => x.InternalFindAsync(
            valueKeyHash,
            It.IsAny<FindValueParams>(),
            It.IsAny<IDhtUpdateRule>(),
            It.IsAny<CancellationToken>()
        ));
        Driver.Verify(x => x.AddValue(_dhtValue));
        AssertExecuteQuery<IDhtValueResult>(0, new DhtFindValue
        {
            Key = valueKeyHash,
            K = k
        });
    }
}