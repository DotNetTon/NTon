using Moq;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Storage;
using NTon.Contracts;
using NTon.TonClient;

namespace NTon.Tests.SmartContracts;

public class SyncDataTest
{
    private static readonly Address Address = Address.CreateRandom(Workchain.Masterchain);
    private static readonly Grams Balance = Grams.FromCoins(10);
    private static readonly AccountExist AccountExist = new()
    {
        Addr = new MsgAddressStd(Address),
        StorageStat = new()
        {
            StorageExtra = StorageExtra.None,
            Used = new()
        },
        Storage = new()
        {
            Balance = new CurrencyCollection { Grams = Balance },
            State = new AccountActive { StateInit = new() }
        }
    };
    private readonly Mock<ITonClient> _clientMock = new();
    private readonly SmartContract _contract;
    public SyncDataTest()
    {
        _clientMock
            .Setup(x => x.SendMessage(It.IsAny<Message>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync<Message, CancellationToken, ITonClient, Message>((x, _) => x);

        _contract = new(_clientMock.Object, Address);

        Assert.Equal(AccountStatus.Nonexist, _contract.Status);
    }

    [Fact]
    public async Task AccountNonexist()
    {
        _clientMock
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount { Account = Account.None });

        await _contract.SyncData(TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.GetShardAccount(Address, It.IsAny<CancellationToken>()), Times.Once());
        _clientMock.VerifyNoOtherCalls();

        Assert.Equal(AccountStatus.Nonexist, _contract.Status);
        Assert.Equal(Grams.Zero, _contract.Balance);
    }

    [Fact]
    public async Task AccountActive()
    {
        Grams balance = Grams.FromCoins(10);

        _clientMock
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount { Account = AccountExist });

        await _contract.SyncData(TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.GetShardAccount(Address, It.IsAny<CancellationToken>()), Times.Once());
        _clientMock.VerifyNoOtherCalls();

        Assert.Equal(AccountStatus.Active, _contract.Status);
        Assert.Equal(balance, _contract.Balance);
    }

    [Fact]
    public async Task AccountUninit()
    {
        Grams balance = Grams.FromCoins(10);

        _clientMock
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount
                {
                    Account = AccountExist with
                    {
                        Storage = AccountExist.Storage with { State = AccountState.Uninit }
                    }
                });

        await _contract.SyncData(TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.GetShardAccount(Address, It.IsAny<CancellationToken>()), Times.Once());
        _clientMock.VerifyNoOtherCalls();

        Assert.Equal(AccountStatus.Uninit, _contract.Status);
        Assert.Equal(balance, _contract.Balance);
    }

    [Fact]
    public async Task AccountFrozen()
    {
        Grams balance = Grams.FromCoins(10);

        _clientMock
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount
            {
                Account = AccountExist with
                {
                    Storage = AccountExist.Storage with { State = new AccountFrozen() }
                }
            });

        await _contract.SyncData(TestContext.Current.CancellationToken);

        _clientMock.Verify(x => x.GetShardAccount(Address, It.IsAny<CancellationToken>()), Times.Once());
        _clientMock.VerifyNoOtherCalls();

        Assert.Equal(AccountStatus.Frozen, _contract.Status);
        Assert.Equal(balance, _contract.Balance);
    }
}