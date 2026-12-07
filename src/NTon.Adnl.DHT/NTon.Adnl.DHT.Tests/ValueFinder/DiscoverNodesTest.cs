using System.Net;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;

namespace NTon.Adnl.DHT.Tests.ValueFinder;

public class DiscoverNodesTest : DhtValueFinderBaseTest
{
    [Fact]
    public async Task ConnectToNewNode()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );
        TaskCompletionSource<IDhtValueResult> tcs1 = new();
        Task request1Task = SetResponseToClient(Clients[0], tcs1.Task);

        valueFinder.StartLookup();
        await request1Task;

        AdnlEd25519KeyPair keys = GetKeys(1);
        DhtNode dhtNode = new()
        {
            Id = keys.PublicKey,
            AddressList = new()
            {
                Addresses = [new UdpAddress(IPAddress.Loopback, 0)]
            }
        };

        dhtNode.Sign(keys);
        CreateClient(keys);

        TaskCompletionSource<IDhtValueResult> tcs2 = new();
        Task request2Task = SetResponseToClient(Clients[1], tcs2.Task);
        tcs1.SetResult(new DhtValueNotFound
        {
            Nodes = new()
            {
                List = [dhtNode]
            }
        });

        await request2Task;

        tcs2.SetResult(new DhtValueFound { Value = ExceptedResult });

        Assert.Equal(ExceptedResult, await valueFinder.Completion);
        Assert.Equal(1, UpdateRule.CheckValueCounter);
        AssertFindValueAll(valueFinder);
    }
}