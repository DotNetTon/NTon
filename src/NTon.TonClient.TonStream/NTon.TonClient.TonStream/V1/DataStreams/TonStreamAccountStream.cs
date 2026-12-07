using NTon.Base.TLB.Transactions;
using NTon.Json;
using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonStream.V1.DataStreams;

public class TonStreamAccountStream(TonStreamClient tonStreamClient, IAddress address)
    : TonStreamStream(tonStreamClient), IAccountStream
{
    public IAddress Address { get; } = address;
    public TransactionIdent? LastTransaction { get; private set; }
    public bool AccountTransactionsEnabled { get; set; } = true;
    public bool AccountStateEnabled { get; set; } = true;
    public event IAccountStream.AccountTransactionEvent OnAccountTransaction = delegate { };
    public event IAccountStream.AccountStateEvent OnAccountState = delegate { };

    private readonly AccountSubscription _subscription = tonStreamClient.Streaming.AccountSubscription;
    protected override Task SubscribeData(CancellationToken cancellationToken)
    {
        _subscription.OnDataReceived += OnData;

        return _subscription.Subscribe(new()
        {
            Addresses = [Address],
            IncludeTransactions = AccountTransactionsEnabled,
            IncludeAccountStates = AccountStateEnabled
        }, cancellationToken);
    }
    protected override Task UnsubscribeData(CancellationToken cancellationToken)
    {
        _subscription.OnDataReceived -= OnData;

        return _subscription.Unsubscribe(new()
        {
            Addresses = [Address]
        }, cancellationToken);
    }
    protected void OnData(AccountNotification data)
    {
        if (
            data.Id.Workchain != Address.Workchain ||
            !data.Accounts.TryGetValue(Address.Address, out AccountNotification.Data accountData)
        )
        {
            return;
        }

        if (accountData.State is not null)
            OnAccountState(accountData.State);

        if (accountData.Transactions is not null)
        {
            Transaction? lastTransaction = null;
            
            foreach (Transaction transaction in accountData.Transactions.Values)
            {
                lastTransaction = transaction;
                OnAccountTransaction(transaction);
            }

            if (lastTransaction is not null)
                LastTransaction = lastTransaction.Ident;
        }
    }
}