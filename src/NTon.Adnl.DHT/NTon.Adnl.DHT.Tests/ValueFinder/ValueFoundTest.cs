using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.ValueFinder;

public class ValueFoundTest : DhtValueFinderBaseTest
{
    /// <summary>
    /// The first and single DHT node has the DHT value.
    /// </summary>
    /// <remarks>
    /// Returns found DHT value.
    /// </remarks>
    [Fact]
    public async Task ConnectedNodeHasValue()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );
        TaskCompletionSource<IDhtValueResult> tcs = new();
        DhtValueFound valueFound = new() { Value = ExceptedResult };
        Task requestTask = SetResponseToClient(Clients[^1], tcs.Task);

        valueFinder.StartLookup();
        await requestTask;

        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(A, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        tcs.SetResult(valueFound);
        Assert.Equal(ExceptedResult, await valueFinder.Completion);
        Assert.Equal(1, UpdateRule.CheckValueCounter);
        AssertFindValueAll(valueFinder);
    }

    /// <summary>
    /// The first and single DHT node has the expired DHT value.
    /// </summary>
    /// <remarks>
    /// Skip it and returns <see cref="DhtException"/> with "Value not found" message.
    /// </remarks>
    [Fact]
    public async Task ExpiredValue()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            cancellationToken: TestContext.Current.CancellationToken
        );
        TaskCompletionSource<IDhtValueResult> tcs = new();
        DhtValueFound valueFound = new() { Value = ExceptedResult with { TTL = 1 } };
        Task requestTask = SetResponseToClient(Clients[^1], tcs.Task);

        valueFinder.StartLookup();
        await requestTask;

        Assert.False(valueFound.Value.Check());
        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(A, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        tcs.SetResult(valueFound);
        await AssertValueNotFound(valueFinder);
        AssertFindValueAll(valueFinder);
    }

    /// <summary>
    /// The first and single DHT node has the DHT value that doesn't pass <see cref="IDhtUpdateRule"/>.
    /// We are accepting DHT value with specified <see cref="IDhtUpdateRule"/>.
    /// </summary>
    /// <remarks>
    /// Skip it and returns <see cref="DhtException"/> with "Value not found" message.
    /// </remarks>
    [Fact]
    public async Task FailedCheckUpdateRule()
    {
        UpdateRule.OnCheckValue = false;

        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );
        TaskCompletionSource<IDhtValueResult> tcs = new();
        DhtValueFound valueFound = new() { Value = ExceptedResult };
        Task requestTask = SetResponseToClient(Clients[^1], tcs.Task);

        valueFinder.StartLookup();
        await requestTask;

        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(A, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        tcs.SetResult(valueFound);
        await AssertValueNotFound(valueFinder);
        Assert.Equal(1, UpdateRule.CheckValueCounter);
        AssertFindValueAll(valueFinder);
    }

    /// <summary>
    /// The first and single DHT node has the DHT value.
    /// We are accepting DHT value with any <see cref="IDhtUpdateRule"/>.
    /// </summary>
    /// <remarks>
    /// Returns found DHT value.
    /// </remarks>
    [Fact]
    public async Task EmptyUpdateRule()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            cancellationToken: TestContext.Current.CancellationToken
        );
        TaskCompletionSource<IDhtValueResult> tcs = new();
        DhtValueFound valueFound = new() { Value = ExceptedResult };
        Task requestTask = SetResponseToClient(Clients[^1], tcs.Task);

        valueFinder.StartLookup();
        await requestTask;

        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(A, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        tcs.SetResult(valueFound);
        Assert.Equal(ExceptedResult, await valueFinder.Completion);
        AssertFindValueAll(valueFinder);
    }
}