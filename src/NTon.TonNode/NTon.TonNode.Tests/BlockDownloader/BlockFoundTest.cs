using Moq;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.BlockDownloader;

public class BlockFoundTest : BlockDownloaderBaseTest
{
    [Fact]
    public async Task VerifiedResponse()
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

        responseMock.SetupGet(x => x.IsLink).Returns(true);
        tcs.SetResult(responseMock.Object);
        IDataFullFilled response = await blockDownloader.Completion;

        Assert.Equal(responseMock.Object, response);
        VerifyStartLookup();
        VerifyIsConnectedAll();
        VerifyExecuteQueryAll(blockDownloader.Query);
        VerifyCompletedResponsesAll(1);
        responseMock.VerifyGet(x => x.IsLink);
    }
}