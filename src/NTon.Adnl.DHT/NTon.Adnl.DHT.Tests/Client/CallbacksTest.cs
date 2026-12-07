using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.Client;

public class CallbacksTest : AdnlDhtBaseTest
{
    private static readonly Hash[] NearestKeys = [
        Hash.FromHex("5FCDE0A0FF55B1E441CC538A058CF866200BAA667E5EA26FD6C64F67B7E1B7A5"),
        Hash.FromHex("6185DAF89837E903F8DE32ACA922971B6F89B05C2861DFB485723DBE7FA5F9FC"),
        Hash.FromHex("73E5F671313B6087AB19D493F5D1EB6B219BEE1D9F83FD91499DE103C54A5B42"),
        Hash.FromHex("1B75DC8D548279BE2FDD60132C0FF3C6DC3708FD5BAE44B63D4FB6E8EB230F2F"),
        Hash.FromHex("2BFBA7647236F9AC1246216FCC69FFD4BA6C418CF642A3D6A9D2C7F7BFBC1FE6"),
        Hash.FromHex("251A9E3C577D1BDDE3DF0B1696D432A9BBD284CB5EC3E28879868703379B0082")
    ];
    private readonly DhtClient _client;
    public CallbacksTest()
    {
        CreateClients(DhtConfigGlobal.MaxK);
        _client = DhtServer.Clients.Values.First();
    }

    [Fact]
    public void OnGetSignedAddressList()
    {
        DhtGetSignedAddressList request = DhtGetSignedAddressList.Instance;

        Assert.Equal(DhtServer.DhtNode, _client.HandleRequest(request));
    }

    [Fact]
    public void OnPing()
    {
        DhtPing ping = DhtPing.CreateRandom();
        DhtPong pong = Assert.IsType<DhtPong>(_client.HandleRequest(ping));

        Assert.Equal(ping.Id, pong.Id);
    }

    [Fact]
    public void OnFindNode()
    {
        DhtFindNode findNode = new()
        {
            K = NearestKeys.Length,
            Key = SelfNodeKey.GetHash(),
        };

        DhtNodes dhtNodes = Assert.IsType<DhtNodes>(_client.HandleRequest(findNode));
        Assert.Equal(findNode.K, dhtNodes.List.Count);

        for (int i = 0; i < dhtNodes.List.Count; i++)
            Assert.Equal(NearestKeys[i], dhtNodes.List[i].Id.GetHash());
    }

    [Fact]
    public void OnFindValueFound()
    {
        DhtFindValue findValue = new()
        {
            K = NearestKeys.Length,
            Key = SelfNodeKey.GetHash(),
        };

        DhtValueFound valueFound = Assert.IsType<DhtValueFound>(_client.HandleRequest(findValue));
        AssertSelfNodeInfo(valueFound.Value);
    }

    [Fact]
    public void OnFindValueNotFound()
    {
        DhtFindValue findValue = new()
        {
            K = NearestKeys.Length,
            Key = SelfNodeKey.GetHash(),
        };

        DhtServer.DataBase.RemoveValue(SelfNodeKey, out _);
        DhtValueNotFound valueNotFound = Assert.IsType<DhtValueNotFound>(_client.HandleRequest(findValue));

        Assert.Equal(findValue.K, valueNotFound.Nodes.List.Count);

        for (int i = 0; i < valueNotFound.Nodes.List.Count; i++)
            Assert.Equal(NearestKeys[i], valueNotFound.Nodes.List[i].Id.GetHash());
    }

    [Fact]
    public void OnStoreSuccess()
    {
        DhtStore store = new()
        {
            Value = new DhtValue
            {
                Id = DhtServer.DhtNode.Id,
                KeyDescription = new()
                {
                    Id = DhtServer.DhtNode.Id,
                    Key = new()
                    {
                        Id = DhtServer.DhtNode.Id.GetHash(),
                        Name = DhtKey.NameAddress
                    },
                    UpdateRule = DhtUpdateRuleAnybody.Instance
                },
                TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + DhtValue.MaxTTL,
                Data = ByteArray.Empty
            }
        };

        Assert.IsType<DhtStored>(_client.HandleRequest(store));
    }
}