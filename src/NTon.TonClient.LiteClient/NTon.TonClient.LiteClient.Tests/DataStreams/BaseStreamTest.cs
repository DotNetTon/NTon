using Moq;
using NTon.TonClient.LiteClient.Hooks;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Tests.DataStreams;

public abstract class BaseStreamTest
{
    protected readonly Mock<ILiteClient> _liteClient = new();
    protected readonly MasterchainInfoHook _mcHook;
    public BaseStreamTest()
    {
        _mcHook = new(_liteClient.Object);
        MasterchainInfoHook? hook;
        _liteClient
            .Setup(x => x.TryGetHook(out hook))
            .Callback((out MasterchainInfoHook hook) => { hook = _mcHook; })
            .Returns(true);
    }
    protected Task SetupMasterchainInfo(IEnumerable<uint> sequences)
    {
        TaskCompletionSource tcs = new();

        var setup = _liteClient.SetupSequence(x => x.ExecuteQueryAsync(
            It.IsAny<GetMasterchainInfo>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>()
        ));

        foreach (uint seqNo in sequences)
        {
            setup = setup.ReturnsAsync(new MasterchainInfo
            {
                Init = null!,
                StateRootHash = null!,
                Last = new()
                {
                    SeqNo = seqNo,
                    FileHash = Hash.Zero,
                    RootHash = Hash.Zero,
                    Shard = 0,
                    Workchain = 0
                }
            });
        }

        setup.Returns(() =>
        {
            tcs.SetResult();

            return Task.Delay(1000).ContinueWith(_ => new MasterchainInfo
            {
                Init = null!,
                StateRootHash = null!,
                Last = new()
                {
                    SeqNo = 0,
                    FileHash = Hash.Zero,
                    RootHash = Hash.Zero,
                    Shard = 0,
                    Workchain = 0
                }
            });
        });

        return tcs.Task;
    }
    protected void VerifyGetMasterchainHook(int count)
    {
        MasterchainInfoHook? hook;
        _liteClient.Verify(x => x.TryGetHook(out hook), Times.Once);
        _liteClient.Verify(x => x.ExecuteQueryAsync(
            It.IsAny<GetMasterchainInfo>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>()
        ), Times.Exactly(count));
    }
}