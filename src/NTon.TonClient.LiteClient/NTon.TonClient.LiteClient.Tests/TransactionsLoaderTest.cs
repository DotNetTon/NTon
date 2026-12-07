using Moq;
using NTon.Base.TLB.Transactions;
using NTon.TonClient.LiteClient.Tests.Mocks;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.Tests;

public class TransactionsLoaderTest
{
    private readonly Mock<ILiteClient> _liteClient = new();
    private readonly AccountId _accountId = new(Address.CreateRandom());
    private readonly TransactionIdent _lastTransaction = new()
    {
        Hash = Hash.CreateRandom(),
        Lt = 12
    };
    private readonly TransactionsLoader _loader;
    public TransactionsLoaderTest()
    {
        _loader = new(_liteClient.Object, _accountId, _lastTransaction);

        Assert.Equal(_accountId, _loader.Address);
        Assert.Equal(_lastTransaction, _loader.LastTransaction);
        Assert.Empty(_loader.Transactions);
        Assert.True(_loader.HasTransactions);
    }

    [Fact]
    public async Task SingleLoadWithEnd()
    {
        Transaction[] returnTransactions = [
            new TransactionMock(_lastTransaction),
            new TransactionMock { Lt = 11, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 10, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 9, Hash = Hash.CreateRandom() }
        ];

        _liteClient
            .Setup(x => x.GetTransactions(It.IsAny<GetTransactions>(), It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new() { Transactions = returnTransactions, Ids = [] });

        Assert.True(await _loader.LoadNext(TestContext.Current.CancellationToken));

        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = _lastTransaction.Hash,
            Lt = _lastTransaction.Lt
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.VerifyNoOtherCalls();

        Assert.Equal(4, _loader.Transactions.Count);
        Assert.False(_loader.HasTransactions);

        for (int i = 0; i < returnTransactions.Length; i++)
            Assert.Equal(returnTransactions[i], _loader.Transactions[i]);

        Assert.False(await _loader.LoadNext(TestContext.Current.CancellationToken));
        _liteClient.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SingleLoadWithoutEnd()
    {
        Transaction[] returnTransactions = [
            new TransactionMock(_lastTransaction),
            new TransactionMock { Lt = 11, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 10, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 9,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 8
            }
        ];

        _liteClient
            .Setup(x => x.GetTransactions(It.IsAny<GetTransactions>(), It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new() { Transactions = returnTransactions, Ids = [] });

        Assert.True(await _loader.LoadNext(TestContext.Current.CancellationToken));

        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = _lastTransaction.Hash,
            Lt = _lastTransaction.Lt
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.VerifyNoOtherCalls();

        Assert.Equal(4, _loader.Transactions.Count);
        Assert.True(_loader.HasTransactions);

        for (int i = 0; i < returnTransactions.Length; i++)
            Assert.Equal(returnTransactions[i], _loader.Transactions[i]);
    }

    [Fact]
    public async Task FewLoadsWithoutEnd()
    {
        Transaction[] returnTransactions1 = [
            new TransactionMock(_lastTransaction),
            new TransactionMock { Lt = 11, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 10, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 9,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 8
            }
        ];
        Transaction[] returnTransactions2 = [
            returnTransactions1[^1],
            new TransactionMock(returnTransactions1[^1].PrevTransactionId),
            new TransactionMock { Lt = 7, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 6,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 5
            }
        ];
        List<Transaction> compareList = [];

        compareList.AddRange(returnTransactions1);
        compareList.AddRange(returnTransactions2.AsSpan(1));

        _liteClient
            .SetupSequence(x => x.GetTransactions(It.IsAny<GetTransactions>(), It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new() { Transactions = returnTransactions1, Ids = [] })
            .ReturnsAsync(() => new() { Transactions = returnTransactions2, Ids = [] });

        Assert.True(await _loader.LoadNext(TestContext.Current.CancellationToken));
        Assert.True(await _loader.LoadNext(TestContext.Current.CancellationToken));

        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = _lastTransaction.Hash,
            Lt = _lastTransaction.Lt
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = returnTransactions1[returnTransactions1.Length - 1].Ident.Hash,
            Lt = returnTransactions1[returnTransactions1.Length - 1].Ident.Lt,
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.VerifyNoOtherCalls();

        Assert.Equal(compareList.Count, _loader.Transactions.Count);
        Assert.True(_loader.HasTransactions);

        for (int i = 0; i < compareList.Count; i++)
            Assert.Equal(compareList[i], _loader.Transactions[i]);
    }

    [Fact]
    public async Task FewLoadsWithEnd()
    {
        Transaction[] returnTransactions1 = [
            new TransactionMock(_lastTransaction),
            new TransactionMock { Lt = 11, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 10, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 9,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 8
            }
        ];
        Transaction[] returnTransactions2 = [
            returnTransactions1[^1],
            new TransactionMock(returnTransactions1[^1].PrevTransactionId),
            new TransactionMock { Lt = 7, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 6, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 5, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 4,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 3
            }
        ];
        Transaction[] returnTransactions3 = [
            returnTransactions1[^1],
            new TransactionMock(returnTransactions1[^1].PrevTransactionId),
            new TransactionMock { Lt = 2, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 1, Hash = Hash.CreateRandom() }
        ];
        List<Transaction> compareList = [];

        compareList.AddRange(returnTransactions1);
        compareList.AddRange(returnTransactions2.AsSpan(1));
        compareList.AddRange(returnTransactions3.AsSpan(1));

        _liteClient
            .SetupSequence(x => x.GetTransactions(It.IsAny<GetTransactions>(), It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new() { Transactions = returnTransactions1, Ids = [] })
            .ReturnsAsync(() => new() { Transactions = returnTransactions2, Ids = [] })
            .ReturnsAsync(() => new() { Transactions = returnTransactions3, Ids = [] });

        await _loader.LoadAll(TestContext.Current.CancellationToken);

        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = _lastTransaction.Hash,
            Lt = _lastTransaction.Lt
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = returnTransactions1[returnTransactions1.Length - 1].Ident.Hash,
            Lt = returnTransactions1[returnTransactions1.Length - 1].Ident.Lt,
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = returnTransactions2[returnTransactions2.Length - 1].Ident.Hash,
            Lt = returnTransactions2[returnTransactions2.Length - 1].Ident.Lt,
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.VerifyNoOtherCalls();

        Assert.Equal(compareList.Count, _loader.Transactions.Count);
        Assert.False(_loader.HasTransactions);

        for (int i = 0; i < compareList.Count; i++)
            Assert.Equal(compareList[i], _loader.Transactions[i]);
    }

    [Fact]
    public async Task InvalidClient()
    {
        Transaction[] returnTransactions1 = [
            new TransactionMock(_lastTransaction),
            new TransactionMock { Lt = 11, Hash = Hash.CreateRandom() },
            new TransactionMock { Lt = 10, Hash = Hash.CreateRandom() },
            new TransactionMock
            {
                Lt = 9,
                Hash = Hash.CreateRandom(),
                PrevTransactionHash = Hash.CreateRandom(),
                PrevTransactionLt = 8
            }
        ];
        Transaction[] returnTransactions2 = [
            returnTransactions1[^1]
        ];

        _liteClient
            .SetupSequence(x => x.GetTransactions(It.IsAny<GetTransactions>(), It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new() { Transactions = returnTransactions1, Ids = [] })
            .ReturnsAsync(() => new() { Transactions = returnTransactions2, Ids = [] });

        Assert.True(await _loader.LoadNext(TestContext.Current.CancellationToken));
        Exception ex = await Assert.ThrowsAsync<Exception>(
            () => _loader.LoadNext(TestContext.Current.CancellationToken)
        );
        Assert.Equal("The TON client does not return older transactions.", ex.Message);

        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = _lastTransaction.Hash,
            Lt = _lastTransaction.Lt
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.Verify(x => x.GetTransactions(new GetTransactions
        {
            AccountId = _accountId,
            Count = int.MaxValue,
            Hash = returnTransactions1[returnTransactions1.Length - 1].Ident.Hash,
            Lt = returnTransactions1[returnTransactions1.Length - 1].Ident.Lt,
        }, It.IsAny<IQueryPrefix>(), It.IsAny<CancellationToken>()), Times.Once);
        _liteClient.VerifyNoOtherCalls();
    }
}