using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.ValueFinder;

public class CancellationTest : DhtValueFinderBaseTest
{
    [Fact]
    public async Task ByTimeout()
    {
        await using DhtValueFinder valueFinder = CreateValueFinder(new()
        {
            A = A,
            Timeout = TimeSpan.FromMilliseconds(50)
        }, cancellationToken: TestContext.Current.CancellationToken);
        TaskCompletionSource<IDhtValueResult> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task requestTask = SetResponseToClient(Clients[^1], tcs.Task);

        valueFinder.StartLookup();
        await requestTask;

        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(A, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        await Assert.ThrowsAsync<DhtException>(() => valueFinder.Completion);

        AssertFindValueAll(valueFinder);
    }

    [Fact]
    public async Task ByCancellationToken()
    {
        CancellationTokenSource cts = new();
        await using DhtValueFinder valueFinder = CreateValueFinder(cancellationToken: cts.Token);
        TaskCompletionSource<IDhtValueResult> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task requestTask = SetResponseToClient(Clients[^1], tcs.Task);

        valueFinder.StartLookup();
        await requestTask;

        Assert.Equal(A, valueFinder.CountTasks);
        Assert.Equal(A, valueFinder.AskedNodes.Count);
        Assert.Equal(0, valueFinder.QueueSize);

        await cts.CancelAsync();
        await Assert.ThrowsAsync<DhtException>(() => valueFinder.Completion);

        AssertFindValueAll(valueFinder);
    }

    [Fact]
    public async Task ByDispose()
    {
        DhtValueFinder valueFinder = CreateValueFinder(cancellationToken: TestContext.Current.CancellationToken);

        await valueFinder.DisposeAsync();
        await Assert.ThrowsAsync<TaskCanceledException>(() => valueFinder.Completion);
    }
}