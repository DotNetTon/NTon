using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.BlockDownloader;

public class CancellationTest : BlockDownloaderBaseTest
{
    [Fact]
    public async Task ByTimeout()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );
        blockDownloader.ResponseTimeout = TimeSpan.FromMilliseconds(50);

        TaskCompletionSource<IDataFull> tcs = new();
        Task requestTask = SetResponseToClient(Clients.Values.First(), tcs.Task);

        blockDownloader.StartLookup();
        await requestTask;

        Assert.Equal(0, blockDownloader.QueueSize);

        var ex = await Assert.ThrowsAsync<DownloadBlockException>(() => blockDownloader.Completion);

        Assert.Equal("Block not found.", ex.Message);
        VerifyStartLookup();
        VerifyIsConnectedAll();
        VerifyExecuteQueryAll(blockDownloader.Query);
        VerifyCanceledResponsesAll(1);
    }

    [Fact]
    public async Task ByCancellationToken()
    {
        using CancellationTokenSource cts = new();
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            cts.Token
        );

        TaskCompletionSource<IDataFull> tcs = new();
        Task requestTask = SetResponseToClient(Clients.Values.First(), tcs.Task);

        blockDownloader.StartLookup();
        await requestTask;

        Assert.Equal(0, blockDownloader.QueueSize);

        await cts.CancelAsync();
        var ex = await Assert.ThrowsAsync<DownloadBlockException>(() => blockDownloader.Completion);

        Assert.Equal("Block not found.", ex.Message);
        VerifyStartLookup();
        VerifyIsConnectedAll();
        VerifyExecuteQueryAll(blockDownloader.Query);
    }

    [Fact]
    public async Task ByDispose()
    {
        var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        await blockDownloader.DisposeAsync();
        await Assert.ThrowsAsync<TaskCanceledException>(() => blockDownloader.Completion);
    }
}