using Moq;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.BlockDownloader;

public class ConcurrencyTest : BlockDownloaderBaseTest
{
    /// <summary>
    /// If one of the nodes responds with <see cref="IDataFullFilled"/>,
    /// we will stop the lookup process and returns found block.
    /// </summary>
    /// <remarks>
    /// The last node was skipped.
    /// </remarks>
    [Fact]
    public async Task StopOnFirstBlockFound()
    {
        CreateClients(1);
        Assert.Equal(2, Clients.Count);

        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        TaskCompletionSource<IDataFull> tcs = new();
        Mock<IDataFullFilled> responseMock = new();
        Mock<ITonNodeClient> firstClient = Clients.Values.First();
        Mock<ITonNodeClient> lastClient = Clients.Values.Last();
        Task requestTask1 = SetResponseToClient(firstClient, tcs.Task);
        Task requestTask2 = SetResponseToClient(lastClient, tcs.Task);

        blockDownloader.StartLookup();
        await requestTask1;

        Assert.Equal(1, blockDownloader.QueueSize);

        tcs.SetResult(responseMock.Object);
        IDataFullFilled response = await blockDownloader.Completion;

        Assert.Equal(1, blockDownloader.QueueSize);
        Assert.False(requestTask2.IsCompleted);
        Assert.Equal(responseMock.Object, response);
        VerifyStartLookup();
        VerifyIsConnected(firstClient);
        VerifyExecuteQuery(firstClient, blockDownloader.Query);
        VerifyCompletedResponse(firstClient, 1);
        Assert.Equal(1, blockDownloader.QueueSize);
    }

    /// <summary>
    /// Check the situation when the number of clients less than the number of workers (poll processes)
    /// </summary>
    /// <remarks>
    /// Should not return "Block not found".
    /// </remarks>
    [Fact]
    public async Task TooMuchWorkers()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken,
            2
        );

        TaskCompletionSource<IDataFull> tcs = new();
        Mock<IDataFullFilled> responseMock = new();
        Mock<ITonNodeClient> client = Clients.Values.First();
        Task requestTask1 = SetResponseToClient(client, tcs.Task);

        blockDownloader.StartLookup();
        await requestTask1;

        Assert.Equal(-1, blockDownloader.QueueSize);
        Assert.Equal(1,  blockDownloader.CountTasks);

        tcs.SetResult(responseMock.Object);
        IDataFullFilled response = await blockDownloader.Completion;

        Assert.Equal(responseMock.Object, response);
        VerifyStartLookup();
        VerifyIsConnected(client);
        VerifyExecuteQuery(client, blockDownloader.Query);
        VerifyCompletedResponse(client, 1);
        Assert.Equal(-1, blockDownloader.QueueSize);
    }
}