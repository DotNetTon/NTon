using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.ValueFinder;

public class ValueNotFoundTest : DhtValueFinderBaseTest
{
    /// <summary>
    /// The first and single DHT node has no the DHT value and returns an empty DHT nodes list to ask.
    /// </summary>
    /// <remarks>
    /// Returns <see cref="DhtException"/> with "Value not found" message.
    /// </remarks>
    [Fact]
    public async Task EmptyNodesList()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            cancellationToken: TestContext.Current.CancellationToken
        );
        DhtValueNotFound valueNotFound = new() { Nodes = DhtNodes.Empty };
        Task requestTask = SetResponseToAllClients(valueNotFound);

        valueFinder.StartLookup();

        await requestTask;
        await AssertValueNotFound(valueFinder);
        AssertFindValueAll(valueFinder);
    }

    /// <summary>
    /// The first and single DHT node has no the DHT value and returns a DHT node to ask with an invalid signature.
    /// </summary>
    /// <remarks>
    /// Returns <see cref="DhtException"/> with "Value not found" message.
    /// </remarks>
    [Fact]
    public async Task SkipNotVerifiedNode()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            cancellationToken: TestContext.Current.CancellationToken
        );
        AdnlEd25519KeyPair clientKeys = GetKeys(Clients.Count);
        DhtValueNotFound valueNotFound = new()
        {
            Nodes = new()
            {
                List = [
                    new DhtNode
                    {
                        Id = clientKeys.PublicKey,
                        AddressList = new() { Addresses = [] }
                    }
                ]
            }
        };
        Task requestTask = SetResponseToAllClients(valueNotFound);

        valueFinder.StartLookup();

        await requestTask;
        await AssertValueNotFound(valueFinder);
        AssertFindValueAll(valueFinder);
    }

    /// <summary>
    /// The first and single DHT node has no the DHT value and returns a DHT node to ask that asked already.
    /// </summary>
    /// <remarks>
    /// Returns <see cref="DhtException"/> with "Value not found" message.
    /// </remarks>
    [Fact]
    public async Task SkipAskedNodes()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            cancellationToken: TestContext.Current.CancellationToken
        );
        DhtValueNotFound valueNotFound = new()
        {
            Nodes = new() { List = [.. DhtServer.Clients.Values.Select(x => x.DhtNode!)] }
        };
        Task requestTask = SetResponseToAllClients(valueNotFound);

        valueFinder.StartLookup();

        await requestTask;
        await AssertValueNotFound(valueFinder);
        AssertFindValueAll(valueFinder);
    }

    /// <summary>
    /// The first and single DHT node has failed a query.
    /// </summary>
    /// <remarks>
    /// Returns <see cref="DhtException"/> with "Value not found" message.
    /// </remarks>
    [Fact]
    public async Task QueryFailed()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            cancellationToken: TestContext.Current.CancellationToken
        );

        TaskCompletionSource<IDhtValueResult> tcs = new();
        Task requestTask = SetResponseToClient(Clients[0], tcs.Task);

        valueFinder.StartLookup();
        await requestTask;

        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(0, valueFinder.QueueSize);

        tcs.SetException(new Exception());
        await AssertValueNotFound(valueFinder);
        AssertFindValueAll(valueFinder);
    }
}