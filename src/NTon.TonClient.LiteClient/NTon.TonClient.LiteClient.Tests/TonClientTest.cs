using Moq;
using NTon.Adnl.Connections.Tcp;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.TL;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Tests;

public class TonClientTest
{
    private readonly Mock<IAdnlTcpClient> _client = new();
    private readonly LiteClient _liteClient;
    public TonClientTest()
    {
        _liteClient = new(_client.Object);
    }

    [Fact]
    public async Task GetAccountState()
    {
        IAddress address = Address.CreateRandom();

        _client
            .Setup(x => x.ExecuteQuery<MasterchainInfo>(It.IsAny<ITLSchema>(), It.IsAny<Hash>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MasterchainInfo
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

        _client
            .SetupSequence(x => x.ExecuteQuery<AccountState>(It.IsAny<ITLSchema>(), It.IsAny<Hash>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountState
            {
                Id = null!,
                ShardBlock = null!,
                Proof = null!,
                Account = new Base.TLB.AccountInfo.AccountExist
                {
                    Addr = null!,
                    Storage = null!,
                    StorageStat = null!
                }
            });

        ShardAccount shardAccount = await _liteClient.GetShardAccount(
            address,
            TestContext.Current.CancellationToken
        );

        Assert.NotNull(shardAccount);

        _client.Verify(x => x.ExecuteQuery<MasterchainInfo>(new LiteQuery
        {
            Data = GetMasterchainInfo.Instance
        }, It.IsAny<Hash>(), It.IsAny<CancellationToken>()), Times.Once);
        _client.Verify(x => x.ExecuteQuery<AccountState>(new LiteQuery
        {
            Data = new GetAccountState
            {
                AccountId = new(address),
                Id = new() { Workchain = 0, Shard = 0, SeqNo = 0, FileHash = Hash.Zero, RootHash = Hash.Zero }
            }
        }, It.IsAny<Hash>(), It.IsAny<CancellationToken>()), Times.Once);
        _client.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RunSmcMethod()
    {
        IAddress address = Address.CreateRandom();
        string method = "method";
        VmStack @params = new([new VmValueTinyInt(11)]);
        VmStack resultCompare = new([new VmValueInt(1111)]);

        _client
            .Setup(x => x.ExecuteQuery<MasterchainInfo>(It.IsAny<ITLSchema>(), It.IsAny<Hash>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MasterchainInfo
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

        _client
            .Setup(x => x.ExecuteQuery<RunMethodResult>(It.IsAny<ITLSchema>(), It.IsAny<Hash>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RunMethodResult
            {
                Id = null!,
                ShardBlock = null!,
                ShardProof = null!,
                LibExtras = null!,
                ExitCode = 0,
                Result = resultCompare
            });

        VmStack result = await _liteClient.RunSmcMethod(
            address,
            method,
            @params,
            TestContext.Current.CancellationToken
        );

        Assert.NotNull(result);
        Assert.Equal(resultCompare, result);

        _client.Verify(x => x.ExecuteQuery<MasterchainInfo>(new LiteQuery
        {
            Data = GetMasterchainInfo.Instance
        }, It.IsAny<Hash>(), It.IsAny<CancellationToken>()), Times.Once);
        _client.Verify(x => x.ExecuteQuery<RunMethodResult>(new LiteQuery
        {
            Data = new RunSmcMethod
            {
                Account = new(address),
                Id = new() { Workchain = 0, Shard = 0, SeqNo = 0, FileHash = Hash.Zero, RootHash = Hash.Zero },
                Method = method,
                Mode = RunMethodMode.Result,
                Params = new(@params)
            }
        }, It.IsAny<Hash>(), It.IsAny<CancellationToken>()), Times.Once);
        _client.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SendMessage()
    {
        Message message = new()
        {
            Info = new ExtInMsgInfo
            {
                Source = MsgAddress.None,
                Destination = new MsgAddressStd(Address.CreateRandom())
            }
        };

        _client
            .SetupSequence(x => x.ExecuteQuery<SendMsgStatus>(It.IsAny<ITLSchema>(), It.IsAny<Hash>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SendMsgStatus { Status = 1 })
            .ReturnsAsync(new SendMsgStatus { Status = 2 });

        Message sentMessage = await _liteClient.SendMessage(message, TestContext.Current.CancellationToken);

        Assert.NotNull(sentMessage);
        Assert.Equal(sentMessage, message);

        await Assert.ThrowsAsync<LiteClientException>(
            () => _liteClient.SendMessage(message, TestContext.Current.CancellationToken)
        );

        _client.Verify(x => x.ExecuteQuery<SendMsgStatus>(new LiteQuery
        {
            Data = new SendMessage { Message = new(message) },
        }, It.IsAny<Hash>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _client.VerifyNoOtherCalls();
    }
}