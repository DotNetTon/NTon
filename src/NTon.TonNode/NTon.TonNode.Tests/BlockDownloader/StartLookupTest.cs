using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.BlockDownloader;

public class StartLookupTest : BlockDownloaderBaseTest
{
    [Fact]
    public async Task DoubleStart()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        blockDownloader.StartLookup();
        var ex = Assert.Throws<InvalidOperationException>(blockDownloader.StartLookup);
        Assert.Equal("The process of downloading the block started already.", ex.Message);
        VerifyStartLookup();
        VerifyIsConnectedAll();
        VerifyExecuteQueryAll(blockDownloader.Query);
        VerifyInvalidResponsesAll(1);
    }

    [Fact]
    public async Task DisposeWithoutStart()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task StartAfterDispose()
    {
        var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        await blockDownloader.DisposeAsync();
        Assert.Throws<ObjectDisposedException>(blockDownloader.StartLookup);
    }

    [Fact]
    public async Task EmptyClientsList()
    {
        await using var blockDownloader = CreateBlockDownloader(
            GetCapabilities.Instance,
            _ => true,
            TestContext.Current.CancellationToken
        );

        Clients.Clear();

        var ex = Assert.Throws<DownloadBlockException>(blockDownloader.StartLookup);
        Assert.Equal("Clients list is empty.", ex.Message);
        Overlay.VerifyGet(x => x.Clients);
    }
}