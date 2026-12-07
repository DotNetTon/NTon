using Moq;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Transactions;
using NTon.TonClient.LiteClient.DataStreams;
using NTon.TonClient.LiteClient.Tests.Mocks;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Tests.DataStreams;

public class AccountTransactionsStreamTest : BaseStreamTest
{
    private readonly AccountStream _stream;
    private readonly List<Transaction> _newTransactions = [];
    private readonly List<Exception> _errors = [];
    public AccountTransactionsStreamTest()
    {
        _stream = new(_liteClient.Object, new Address(Hash.Zero));
        _stream.OnAccountTransaction += _newTransactions.Add;
        _stream.OnError += _errors.Add;
    }

    [Fact]
    public async Task NonExistsAccount()
    {
        _liteClient
            .Setup(x => x.GetAccountState(It.IsAny<GetAccountState>(), It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(GetAccountState(Account.None));

        Task tcs = SetupMasterchainInfo([1]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(2);
        _liteClient.Verify(x => x.GetAccountState(It.IsAny<GetAccountState>(), It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Empty(_newTransactions);
        Assert.Null(_stream.LastTransaction);
        Assert.Null(_stream.LastLoadedTransaction);
    }

    [Fact]
    public async Task NonExistsLastTransaction()
    {
        AccountExist accountExist = new()
        {
            Addr = null!,
            Storage = null!,
            StorageStat = null!
        };

        SetupGetAccountState([(accountExist, null)]);
        Task tcs = SetupMasterchainInfo([1]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(2);
        VerifyGetAccountState(1);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Empty(_newTransactions);
        Assert.Null(_stream.LastTransaction);
        Assert.Null(_stream.LastLoadedTransaction);
    }

    [Fact]
    public async Task LastTransactionNotChanged()
    {
        AccountExist accountExist = new()
        {
            Addr = null!,
            Storage = null!,
            StorageStat = null!
        };

        SetupGetAccountState([
            (accountExist with { }, null),
            (accountExist with { }, null)
        ]);
        Task tcs = SetupMasterchainInfo([1, 2]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(3);
        VerifyGetAccountState(2);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Empty(_newTransactions);
        Assert.Null(_stream.LastTransaction);
        Assert.Null(_stream.LastLoadedTransaction);
    }

    [Fact]
    public async Task NoNewTransactions()
    {
        TransactionIdent lastTransaction = new()
        {
            Hash = Hash.CreateRandom(),
            Lt = 10
        };
        AccountExist accountExist = new()
        {
            Addr = null!,
            Storage = null!,
            StorageStat = null!
        };

        SetupGetAccountState([(accountExist, lastTransaction)]);
        Task tcs = SetupMasterchainInfo([1]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(2);
        VerifyGetAccountState(1);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Empty(_newTransactions);
        Assert.Equal(lastTransaction, _stream.LastTransaction);
        Assert.Equal(lastTransaction, _stream.LastLoadedTransaction);
    }

    [Fact]
    public async Task SingleLoad()
    {
        TransactionIdent prevTransaction = new()
        {
            Hash = Hash.CreateRandom(),
            Lt = 10
        };
        TransactionIdent lastTransaction = new()
        {
            Hash = Hash.CreateRandom(),
            Lt = 12
        };
        Transaction[] returnTransactions = [
            new TransactionMock(lastTransaction),
            new TransactionMock { Lt = 11, Hash = Hash.CreateRandom() },
            new TransactionMock(prevTransaction),
            new TransactionMock { Lt = 9, Hash = Hash.CreateRandom() }
        ];
        AccountExist accountExist = new()
        {
            Addr = null!,
            Storage = null!,
            StorageStat = null!
        };

        SetupGetAccountState([
            (accountExist with { }, prevTransaction),
            (accountExist with { }, lastTransaction)
        ]);
        SetupGetTransactions([returnTransactions]);
        Task tcs = SetupMasterchainInfo([1, 2]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(3);
        VerifyGetAccountState(2);
        VerifyGetTransactions(lastTransaction);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Equal(2, _newTransactions.Count);
        Assert.Equal(returnTransactions[1], _newTransactions[0]);
        Assert.Equal(returnTransactions[0], _newTransactions[1]);
        Assert.Equal(lastTransaction, _stream.LastTransaction);
        Assert.Equal(lastTransaction, _stream.LastLoadedTransaction);
    }

    [Fact]
    public async Task FewLoads()
    {
        TransactionIdent prevTransaction = new()
        {
            Hash = Hash.CreateRandom(),
            Lt = 10
        };
        TransactionIdent lastTransaction = new()
        {
            Hash = Hash.CreateRandom(),
            Lt = 19
        };
        Transaction[] returnTransactions1 = [
            new TransactionMock(lastTransaction),
            new TransactionMock { Lt = 18, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 17, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 16,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 15
            }
        ];
        Transaction[] returnTransactions2 = [
            returnTransactions1[^1],
            new TransactionMock(returnTransactions1[^1].PrevTransactionId),
            new TransactionMock { Lt = 14, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 13,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 12
            }
        ];
        Transaction[] returnTransactions3 = [
            returnTransactions2[^1],
            new TransactionMock(returnTransactions2[^1].PrevTransactionId),
            new TransactionMock { Lt = 11, Hash = Hash.CreateRandom() },
            new TransactionMock(prevTransaction),
            new TransactionMock { Lt = 9, Hash = Hash.CreateRandom() }
        ];
        List<Transaction> compareList = [];
        AccountExist accountExist = new()
        {
            Addr = null!,
            Storage = null!,
            StorageStat = null!
        };

        compareList.AddRange(returnTransactions1);
        compareList.AddRange(returnTransactions2.AsSpan(1));
        compareList.AddRange(returnTransactions3.AsSpan(1, 2));

        SetupGetAccountState([
            (accountExist with { }, prevTransaction),
            (accountExist with { }, lastTransaction)
        ]);
        SetupGetTransactions([
            returnTransactions1,
            returnTransactions2,
            returnTransactions3
        ]);
        Task tcs = SetupMasterchainInfo([1, 2]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(3);
        VerifyGetAccountState(2);
        VerifyGetTransactions(lastTransaction);
        VerifyGetTransactions(returnTransactions1[^1].Ident);
        VerifyGetTransactions(returnTransactions2[^1].Ident);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Equal(compareList.Count, _newTransactions.Count);

        for (int i = 0, q = _newTransactions.Count - 1; i < compareList.Count; i++, q--)
            Assert.Equal(compareList[i], _newTransactions[q]);

        Assert.Equal(lastTransaction, _stream.LastTransaction);
        Assert.Equal(lastTransaction, _stream.LastLoadedTransaction);
    }

    [Fact]
    public async Task FirstTransaction()
    {
        TransactionIdent lastTransaction = new()
        {
            Hash = Hash.CreateRandom(),
            Lt = 10
        };
        Transaction transaction = new TransactionMock(lastTransaction);
        AccountExist accountExist = new()
        {
            Addr = null!,
            Storage = null!,
            StorageStat = null!
        };

        SetupGetAccountState([
            (accountExist with { }, null),
            (accountExist with { }, lastTransaction)
        ]);
        SetupGetTransactions([new[] { transaction }]);
        Task tcs = SetupMasterchainInfo([1, 2]);

        await _stream.StartAsync(TestContext.Current.CancellationToken);
        await tcs;

        VerifyGetMasterchainHook(3);
        VerifyGetAccountState(2);
        VerifyGetTransactions(lastTransaction);
        _liteClient.VerifyNoOtherCalls();

        Assert.Empty(_errors);
        Assert.Single(_newTransactions);
        Assert.Equal(transaction, _newTransactions[0]);
        Assert.Equal(lastTransaction, _stream.LastTransaction);
        Assert.Equal(lastTransaction, _stream.LastLoadedTransaction);
    }
    private void SetupGetAccountState(IEnumerable<(Account, TransactionIdent?)> accounts)
    {
        var setup = _liteClient.SetupSequence(x => x.GetAccountState(
            It.IsAny<GetAccountState>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>())
        );

        foreach ((Account, TransactionIdent?) account in accounts)
            setup = setup.ReturnsAsync(GetAccountState(account.Item1, account.Item2));
    }
    private void SetupGetTransactions(IEnumerable<ReadOnlyMemory<Transaction>> responses)
    {
        var setup = _liteClient.SetupSequence(x => x.GetTransactions(
            It.IsAny<GetTransactions>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>()
        ));

        foreach (ReadOnlyMemory<Transaction> transactions in responses)
            setup = setup.ReturnsAsync(() => new() { Transactions = transactions, Ids = [] });
    }
    private static TL.AccountState GetAccountState(Account account, TransactionIdent? lastTransaction = null)
    {
        return new()
        {
            Id = null!,
            ShardBlock = null!,
            Account = account,
            Proof = new()
            {
                ShardStateProof = new(new ShardStateUnsplit
                {
                    ShardId = new(),
                    OutMsgQueueInfo = new(),
                    ShardAccounts = lastTransaction != null ? new()
                    {
                        {
                            Hash.Zero,
                            new ShardAccount
                            {
                                LastTransactionHash = lastTransaction.Hash,
                                LastTransactionLt = lastTransaction.Lt,
                                Account = null!
                            }
                        }
                    } : []
                })
            }
        };
    }
    private void VerifyGetAccountState(int count)
    {
        _liteClient.Verify(x => x.GetAccountState(
            It.IsAny<GetAccountState>(),
            It.IsAny<IQueryPrefix>(),
            It.IsAny<CancellationToken>()
        ), Times.Exactly(count));
    }
    private void VerifyGetTransactions(TransactionIdent lastTransaction)
    {
        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = new(_stream.Address),
            Count = int.MaxValue,
            Hash = lastTransaction.Hash,
            Lt = lastTransaction.Lt
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}