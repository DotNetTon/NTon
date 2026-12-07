using Moq;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.ValueFinder;

public class ConcurrencyTest : DhtValueFinderBaseTest
{
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        CreateClient(GetKeys(1));

        Assert.Equal(2, Clients.Count);
    }

    /// <summary>
    /// If one of the nodes responds with <see cref="DhtValueNotFound"/>, we will wait to respond of the last node.
    /// </summary>
    /// <remarks>
    /// The last node responds with <see cref="DhtValueFound"/> and found DHT value will be returned.
    /// </remarks>
    [Fact]
    public async Task WaitLastNodeResponse()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );
        TaskCompletionSource<IDhtValueResult> foundTcs = new();
        TaskCompletionSource<IDhtValueResult> notFoundTcs = new();
        DhtValueFound valueFound = new() { Value = ExceptedResult };
        DhtValueNotFound valueNotFound = new() { Nodes = DhtNodes.Empty };
        Task request0Task = SetResponseToClient(Clients[0], notFoundTcs.Task);
        Task request1Task = SetResponseToClient(Clients[1], foundTcs.Task);

        valueFinder.StartLookup();

        await request0Task;

        Assert.False(request1Task.IsCompleted);
        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(2, valueFinder.AskedNodes.Count);
        Assert.Equal(1, valueFinder.QueueSize);

        notFoundTcs.SetResult(valueNotFound);
        await request1Task;

        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(2, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        foundTcs.SetResult(valueFound);

        Assert.Equal(ExceptedResult, await valueFinder.Completion);
        Assert.Equal(1, UpdateRule.CheckValueCounter);
        AssertFindValueAll(valueFinder);
    }

    /// <summary>
    /// If one of the nodes responds with <see cref="DhtValueFound"/>,
    /// we will stop the lookup process and returns found DHT value.
    /// </summary>
    /// <remarks>
    /// The last node was skipped.
    /// </remarks>
    [Fact]
    public async Task StopOnFirstValueFound()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );
        TaskCompletionSource<IDhtValueResult> foundTcs = new();
        TaskCompletionSource<IDhtValueResult> notFoundTcs = new();
        DhtValueFound valueFound = new() { Value = ExceptedResult };
        DhtValueNotFound valueNotFound = new() { Nodes = DhtNodes.Empty };
        Task request0Task = SetResponseToClient(Clients[0], foundTcs.Task);
        Task request1Task = SetResponseToClient(Clients[1], notFoundTcs.Task);

        valueFinder.StartLookup();

        await request0Task;

        Assert.False(request1Task.IsCompleted);
        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(2, valueFinder.AskedNodes.Count);
        Assert.Equal(1, valueFinder.QueueSize);

        foundTcs.SetResult(valueFound);
        notFoundTcs.SetResult(valueNotFound);

        Assert.Equal(ExceptedResult, await valueFinder.Completion);
        Assert.False(request1Task.IsCompleted);
        Assert.Equal(0, valueFinder.CountTasks);
        Assert.Equal(2, valueFinder.AskedNodes.Count);
        Assert.Equal(1, valueFinder.QueueSize);
        Assert.Equal(1, UpdateRule.CheckValueCounter);
        AssertExecuteQuery<IDhtValueResult>(0, valueFinder.Request);
    }

    /// <summary>
    /// Check the situation when the number of clients less than the number of workers (poll processes)
    /// </summary>
    /// <remarks>
    /// Should not return <see cref="DhtValueNotFound"/>.
    /// </remarks>
    [Fact]
    public async Task TooMuchWorkers()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(
            new FindValueParams { A = 3 },
            UpdateRule,
            TestContext.Current.CancellationToken
        );

        TaskCompletionSource<IDhtValueResult> foundTcs = new();
        DhtValueFound valueFound = new() { Value = ExceptedResult };
        Task request0Task = SetResponseToClient(Clients[0], foundTcs.Task);
        Task request1Task = SetResponseToClient(Clients[1], foundTcs.Task);

        valueFinder.StartLookup();

        await request0Task;
        await request1Task;

        Assert.Equal(Clients.Count, valueFinder.CountTasks);
        Assert.Equal(Clients.Count, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        foundTcs.SetResult(valueFound);

        Assert.Equal(ExceptedResult, await valueFinder.Completion);
        Assert.Equal(0, valueFinder.CountTasks);
        Assert.Equal(Clients.Count, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);
        Assert.Equal(1, UpdateRule.CheckValueCounter);
        AssertExecuteQuery<IDhtValueResult>(0, valueFinder.Request);
    }

    /// <summary>
    /// Nodes queue will be ordered by <see cref="DhtNode.Distance"/>
    /// </summary>
    [Fact]
    public async Task NodeOrder()
    {
        CreateClient(GetKeys(2));
        CreateClient(GetKeys(3));

        await using DhtValueFinder valueFinder = CreateValueFinder(
            updateRule: UpdateRule,
            cancellationToken: TestContext.Current.CancellationToken
        );

        DhtValueNotFound valueNotFound = new() { Nodes = DhtNodes.Empty };
        Task[] requestTasks = new Task[Clients.Count]; 
        DhtNode.Distance[] distances = new DhtNode.Distance[Clients.Count];
        int[] expectedOrder = new int[Clients.Count];
        List<Task> actualOrder = new(Clients.Count);
        Task[] completion = new Task[Clients.Count];

        for (int i = 0; i < requestTasks.Length; i++)
        {
            Mock<DhtClient> client = Clients[i];
            TaskCompletionSource<IDhtValueResult> tcs = new();
            Task requestTask = SetResponseToClient(client, tcs.Task);

            requestTasks[i] = requestTask;
            distances[i] = client.Object.DhtNode!.WithDistance(KeyHash);
            completion[i] = requestTask.ContinueWith(t =>
            {
                lock (actualOrder)
                    actualOrder.Add(t);

                tcs.SetResult(valueNotFound);
            }, TestContext.Current.CancellationToken);
        }

        distances.Sort();

        for (int i = 0; i < expectedOrder.Length; i++)
            expectedOrder[i] = Clients.FindIndex(x => x.Object.DhtNode!.Equals(distances[i].DhtNode));

        valueFinder.StartLookup();

        await AssertValueNotFound(valueFinder);
        await Task.WhenAll(completion);
        AssertFindValueAll(valueFinder);
        Assert.Equal(4, actualOrder.Count);
        Assert.Equal([2, 0, 1, 3], expectedOrder);

        for (int i = 0; i < actualOrder.Count; i++)
            Assert.Equal(expectedOrder[i], requestTasks.IndexOf(actualOrder[i]));
    }
}