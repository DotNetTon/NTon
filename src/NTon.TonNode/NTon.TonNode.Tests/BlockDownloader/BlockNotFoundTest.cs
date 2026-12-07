using Moq;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.BlockDownloader;

public class BlockNotFoundTest : BlockDownloaderBaseTest
{
    [Fact]
    public async Task EmptyResponse()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        TaskCompletionSource<IDataFull> tcs = new();
        Task requestTask = SetResponseToClient(Clients.Values.First(), tcs.Task);

        blockDownloader.StartLookup();
        await requestTask;

        Assert.Equal(0, blockDownloader.QueueSize);

        tcs.SetResult(DataFullEmpty.Instance);
        var ex = await Assert.ThrowsAsync<DownloadBlockException>(() => blockDownloader.Completion);

        Assert.Equal("Block not found.", ex.Message);
        VerifyStartLookup();
        VerifyIsConnectedAll();
        VerifyExecuteQueryAll(blockDownloader.Query);
        VerifyInvalidResponsesAll(1);
    }

    [Fact]
    public async Task SkipNotConnected()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        Clients.Values.First().SetupGet(x => x.IsConnected).Returns(false);

        blockDownloader.StartLookup();

        var ex = await Assert.ThrowsAsync<DownloadBlockException>(() => blockDownloader.Completion);

        Assert.Equal("Block not found.", ex.Message);
        VerifyStartLookup();
        VerifyIsConnectedAll();
    }

    [Fact]
    public async Task QueryFailed()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        TaskCompletionSource<IDataFull> tcs = new();
        Task requestTask = SetResponseToClient(Clients.Values.First(), tcs.Task);

        blockDownloader.StartLookup();
        await requestTask;

        Assert.Equal(0, blockDownloader.QueueSize);

        tcs.SetException(new Exception());
        var ex = await Assert.ThrowsAsync<DownloadBlockException>(() => blockDownloader.Completion);

        Assert.Equal("Block not found.", ex.Message);
        VerifyStartLookup();
        VerifyIsConnectedAll();
        VerifyExecuteQueryAll(blockDownloader.Query);
    }

    [Fact]
    public async Task NotVerifiedResponse()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            data => data.IsLink,
            TestContext.Current.CancellationToken
        );

        TaskCompletionSource<IDataFull> tcs = new();
        Mock<IDataFullFilled> responseMock = new();
        Task requestTask = SetResponseToClient(Clients.Values.First(), tcs.Task);

        blockDownloader.StartLookup();
        await requestTask;

        Assert.Equal(0, blockDownloader.QueueSize);

        tcs.SetResult(responseMock.Object);
        var ex = await Assert.ThrowsAsync<DownloadBlockException>(() => blockDownloader.Completion);

        Assert.Equal("Block not found.", ex.Message);
        VerifyStartLookup();
        VerifyIsConnectedAll();
        VerifyExecuteQueryAll(blockDownloader.Query);
        VerifyInvalidResponsesAll(1);
        responseMock.VerifyGet(x => x.IsLink);
    }
}