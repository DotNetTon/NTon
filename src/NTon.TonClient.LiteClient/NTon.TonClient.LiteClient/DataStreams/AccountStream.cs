using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Transactions;
using NTon.TonClient.DataStreams;
using NTon.TonClient.LiteClient.TL;
using AccountState = NTon.TonClient.LiteClient.TL.AccountState;

namespace NTon.TonClient.LiteClient.DataStreams;

public class AccountStream(ILiteClient client, AccountId accountId)
    : LiteClientDataStream(client), IAccountStream
{
    public IAddress Address { get; } = accountId;
    public TransactionIdent? LastTransaction { get; private set; }
    public TransactionIdent? LastLoadedTransaction { get; private set; }
    public bool AccountTransactionsEnabled { get; set; } = true;
    public bool AccountStateEnabled { get; set; } = true;
    public event IAccountStream.AccountTransactionEvent OnAccountTransaction = delegate { };
    public event IAccountStream.AccountStateEvent OnAccountState = delegate { };

    private readonly AccountId _accountId = new(accountId);
    private readonly CancellationTokenSource _cts = new();
    private bool? _emptyAccount;
    private bool _isDisposed;
    public AccountStream(ILiteClient client, IAddress address) : this(client, new(address)) { }
    public AccountStream(ILiteClient client, AccountId accountId, TransactionIdent? lastTransaction = null)
        : this(client, accountId)
    {
        if (lastTransaction != null)
            LastTransaction = LastLoadedTransaction = lastTransaction;
        else
            _emptyAccount = true;
    }
    public AccountStream(ILiteClient client, IAddress address, TransactionIdent? lastTransaction = null)
        : this(client, new(address), lastTransaction) { }
    public void Reset() => LastTransaction = LastLoadedTransaction = null;
    protected override async Task RequestData(IMasterchainInfo masterchainInfo)
    {
        AccountState accountState = await Client.GetAccountState(new GetAccountState
        {
            Id = masterchainInfo.Last,
            AccountId = _accountId
        }, new WaitMasterchainSeqno
        {
            SeqNo = masterchainInfo.Last.SeqNo,
            Timeout = TimeSpan.FromSeconds(5)
        }, _cts.Token).ConfigureAwait(false);
        ShardAccount shardAccount = accountState.GetShardAccount();

        if (AccountStateEnabled)
            OnAccountState(shardAccount);

        TransactionIdent lastTransaction = shardAccount.LastTransactionId;
        _emptyAccount ??= shardAccount.Account is AccountNone;

        if (!lastTransaction.Equals(LastTransaction))
        {
            if (!_emptyAccount.Value && LastTransaction == null)
            {
                LastTransaction = LastLoadedTransaction = lastTransaction;
            }
            else
            {
                LastTransaction = lastTransaction;

                if (AccountTransactionsEnabled)
                {
                    await FetchNewTransactions(
                        LastTransaction,
                        LastLoadedTransaction,
                        _cts.Token
                    ).ConfigureAwait(false);
                }
            }
        }
    }
    private async Task FetchNewTransactions(
        TransactionIdent startTx,
        TransactionIdent? endTx,
        CancellationToken cancellationToken
    )
    {
        TransactionsLoader loader = new(Client, _accountId, startTx);
        bool endTxExists = false;
        int startIndex = 0;

        while (!endTxExists && await loader.LoadNext(cancellationToken).ConfigureAwait(false))
        {
            while (startIndex < loader.Transactions.Count)
            {
                Transaction transaction = loader.Transactions[startIndex];

                if (
                    endTx != null &&
                    transaction.Lt == endTx.Lt &&
                    transaction.GetHash().Equals(endTx.Hash)
                )
                {
                    endTxExists = true;

                    break;
                }

                startIndex++;
            }
        }

        if (startIndex > 0)
        {
            LastLoadedTransaction = loader.Transactions[0].Ident;

            for (int i = startIndex - 1; i >= 0; i--)
                OnAccountTransaction(loader.Transactions[i]);
        }
    }
    protected override ValueTask DisposeAsyncCore()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            _cts.Cancel();
            _cts.Dispose();
        }

        return ValueTask.CompletedTask;
    }
}