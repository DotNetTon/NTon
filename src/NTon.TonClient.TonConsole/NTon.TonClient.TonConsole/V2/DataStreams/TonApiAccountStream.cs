using NTon.Base.TLB.Shard;
using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonConsole.V2.DataStreams;

public class TonApiAccountStream(TonApiClient tonApiClient, IAddress address)
    : TonApiStream(tonApiClient), IAccountStream
{
    public IAddress Address { get; } = address;
    public TransactionIdent? LastTransaction { get; private set; }
    public bool AccountTransactionsEnabled { get; set; } = true;
    public bool AccountStateEnabled { get; set; } = true;

    public event IAccountStream.AccountTransactionEvent OnAccountTransaction = delegate { };
    public event IAccountStream.AccountStateEvent OnAccountState = delegate { };

    private readonly AccountSubscription _subscription = tonApiClient.Streaming.AccountSubscription;
    private readonly SubscribeAccountParam _subscribeParam = new() { Address = address };
    protected override Task SubscribeData(CancellationToken cancellationToken)
    {
        _subscription.OnDataReceived += OnTonApiAccountTransaction;

        return _subscription.Subscribe(_subscribeParam, cancellationToken);
    }
    protected override Task UnsubscribeData(CancellationToken cancellationToken)
    {
        _subscription.OnDataReceived -= OnTonApiAccountTransaction;

        return _subscription.Unsubscribe(_subscribeParam, cancellationToken);
    }
    protected void OnTonApiAccountTransaction(AccountSubscription.Transaction transaction)
    {
        if (!transaction.Account.AddressEquals(Address))
            return;

        LastTransaction = new()
        {
            Lt = transaction.Lt,
            Hash = transaction.TxHash
        };

        if (AccountTransactionsEnabled)
            _ = FetchAccountTransaction(transaction);

        if (AccountStateEnabled)
            _ = FetchAccountState(transaction);
    }
    protected virtual async Task FetchAccountTransaction(AccountSubscription.Transaction transaction)
    {
        try
        {
            TonApiAccountTransactions transactions = await Client.LiteServer.AccountTransactions(new()
            {
                Address = transaction.Account,
                Count = 1,
                Lt = transaction.Lt,
                Hash = transaction.TxHash
            }).ConfigureAwait(false);

            if (transactions.Transactions.RootCells.Count > 0)
            {
                OnAccountTransaction(
                    transactions.Transactions.RootCells[0].Load<Base.TLB.Transactions.Transaction>()
                );
            }
        }
        catch (Exception e)
        {
            PostError(e);
        }
    }
    protected virtual async Task FetchAccountState(AccountSubscription.Transaction transaction)
    {
        try
        {
            ShardAccount shardAccount = await Client.GetShardAccount(transaction.Account).ConfigureAwait(false);

            OnAccountState(shardAccount);
        }
        catch (Exception e)
        {
            PostError(e);
        }
    }
}