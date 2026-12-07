using System.Collections.Frozen;
using Moq;
using NTon.Adnl.Overlay;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.BlockDownloader;

public abstract class BlockDownloaderBaseTest : IDisposable
{
    protected Dictionary<Hash, Mock<ITonNodeClient>> Clients { get; } = new();
    protected Mock<IShardOverlay<ITonNodeClient>> Overlay { get; } = new();
    protected BlockDownloaderBaseTest()
    {
        CreateClients(1);
        Overlay.SetupGet(x => x.OverlayId).Returns(new PubOverlay
        {
            Name = Hash.CreateRandom()
        });
        Overlay.SetupGet(x => x.Clients).Returns(() =>
        {
            return Clients.ToFrozenDictionary(
                x => x.Key,
                x => x.Value.Object
            );
        });
    }
    protected TonNode.BlockDownloader CreateBlockDownloader(
        ITLSchema request,
        Predicate<IDataFullFilled> responseValidator,
        CancellationToken cancellationToken = default,
        int concurrentTasks = 1
    )
    {
        TonNode.BlockDownloader downloader = new(
            Overlay.Object,
            request,
            responseValidator,
            cancellationToken,
            concurrentTasks
        );

        Assert.Equal(request, downloader.Query.Data);
        Assert.Equal(Overlay.Object.OverlayId.GetHash(), downloader.Query.Overlay);
        Overlay.VerifyGet(x => x.OverlayId);
        Overlay.VerifyGet(x => x.Clients);
        Overlay.VerifyNoOtherCalls();
        Overlay.Invocations.Clear();

        return downloader;
    }
    protected void CreateClients(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Mock<ITonNodeClient> client = new();
            client.SetupGet(x => x.IsConnected).Returns(true);

            Clients.Add(Hash.CreateRandom(), client);
        }
    }
    protected static Task SetResponseToClient(Mock<ITonNodeClient> client, Task<IDataFull> task)
    {
        TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        client
            .Setup(x => x.ExecuteQuery<IDataFull>(
                It.IsAny<ITLSchema>(),
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs.TrySetResult())
            .Returns<ITLSchema, CancellationToken>((_, ct) => task.WaitAsync(ct));

        return tcs.Task;
    }

    protected void VerifyStartLookup()
    {
        Overlay.VerifyGet(x => x.Clients);

        // Occurs on sort clients list of multiple clients
        if (Clients.Count > 1)
        {
            foreach (Mock<ITonNodeClient> client in Clients.Values)
            {
                client.VerifyGet(x => x.ResponseLatency);
                client.VerifyGet(x => x.CanceledResponsesCount);
                client.VerifyGet(x => x.InvalidResponsesCount);
                client.VerifyGet(x => x.CompletedResponsesCount);
            }
        }
    }
    protected void VerifyIsConnectedAll()
    {
        foreach (Mock<ITonNodeClient> client in Clients.Values)
            VerifyIsConnected(client);
    }
    protected static void VerifyIsConnected(Mock<ITonNodeClient> client)
        => client.VerifyGet(x => x.IsConnected);
    protected void VerifyExecuteQueryAll(OverlayQuery overlayQuery)
    {
        foreach (Mock<ITonNodeClient> client in Clients.Values)
            VerifyExecuteQuery(client, overlayQuery);
    }
    protected static void VerifyExecuteQuery(Mock<ITonNodeClient> client, OverlayQuery overlayQuery)
    {
        client.Verify(x => x.ExecuteQuery<IDataFull>(
            overlayQuery,
            It.IsAny<CancellationToken>()
        ));
    }
    protected void VerifyInvalidResponsesAll(int count)
    {
        foreach (Mock<ITonNodeClient> client in Clients.Values)
        {
            client.VerifyGet(x => x.InvalidResponsesCount);
            client.VerifySet(x => x.InvalidResponsesCount = count);
        }
    }
    protected void VerifyCanceledResponsesAll(int count)
    {
        foreach (Mock<ITonNodeClient> client in Clients.Values)
        {
            client.VerifyGet(x => x.CanceledResponsesCount);
            client.VerifySet(x => x.CanceledResponsesCount = count);
        }
    }
    protected void VerifyCompletedResponsesAll(int count)
    {
        foreach (Mock<ITonNodeClient> client in Clients.Values)
            VerifyCompletedResponse(client, count);
    }
    protected static void VerifyCompletedResponse(Mock<ITonNodeClient> client, int count)
    {
        client.VerifyGet(x => x.CompletedResponsesCount);
        client.VerifySet(x => x.CompletedResponsesCount = count);
        client.VerifySet(x => x.ResponseLatency = It.IsAny<TimeSpan>());
    }
    public void Dispose()
    {
        Overlay.VerifyNoOtherCalls();

        foreach (Mock<ITonNodeClient> client in Clients.Values)
            client.VerifyNoOtherCalls();

        GC.SuppressFinalize(this);
    }
}