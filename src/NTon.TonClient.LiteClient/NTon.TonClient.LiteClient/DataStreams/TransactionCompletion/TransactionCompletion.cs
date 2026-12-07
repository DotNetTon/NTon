using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Transactions;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient.DataStreams;

public class TransactionCompletion(ILiteClient client, Message startMessage)
{
    public ILiteClient Client { get; } = client;
    public TransactionChain? Transactions { get; private set; }
    public Message StartMessage { get; } = startMessage;

    public delegate void NewTransactionEvent(Transaction transaction);
    public event NewTransactionEvent OnNewTransaction = delegate { };
    public Task WaitAsync(CancellationToken cancellationToken = default)
    {
        return Load(StartMessage, null, cancellationToken);
    }
    private async Task Load(Message message, TransactionChain? transactionChain, CancellationToken cancellationToken)
    {
        if (message.Info is ExtOutMsgInfo)
            return;

        IAddress address = message.Info switch
        {
            ExtInMsgInfo extInMsgInfo => (MsgAddressStd)extInMsgInfo.Destination,
            IntMsgInfo intMsgInfo => (MsgAddressStd)intMsgInfo.Destination,
            _ => throw new NotImplementedException(message.Info.GetType().Name)
        };
        AccountId accountId = new(address);
        TransactionIdent messageIdent = new() { Hash = message.GetHash(), Lt = message.GetCreatedLt() };
        ShardAccount shardAccount = await Client.GetShardAccount(
            accountId,
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
        TransactionIdent? lastTransaction = shardAccount.Account is AccountExist ? shardAccount.LastTransactionId : null;
        Transaction? messageTransaction = null;

        if (messageIdent.Lt > 0 && lastTransaction != null && lastTransaction.Lt > messageIdent.Lt)
        {
            messageTransaction = await SearchInHistory(
                accountId,
                lastTransaction,
                messageIdent,
                cancellationToken
            ).ConfigureAwait(false);
        }

        if (messageTransaction == null)
        {
            messageTransaction = await WaitTransaction(
                accountId,
                lastTransaction,
                messageIdent,
                cancellationToken
            ).ConfigureAwait(false);
        }

        OnNewTransaction(messageTransaction);

        if (transactionChain == null)
            Transactions = transactionChain = new(messageTransaction);
        else
            transactionChain = transactionChain.AddNextTransaction(messageTransaction);

        foreach (Ref<Message> outMessage in messageTransaction.OutMessages.Values)
            await Load(outMessage.Value, transactionChain, cancellationToken).ConfigureAwait(false);
    }
    private async Task<Transaction> WaitTransaction(
        AccountId accountId,
        TransactionIdent? lastTransaction,
        TransactionIdent messageIdent,
        CancellationToken cancellationToken
    )
    {
        await using AccountStream waiter = new(Client, accountId, lastTransaction);
        TaskCompletionSource<Transaction> cts = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using (cancellationToken.Register(() => cts.TrySetCanceled(cancellationToken)))
        {
            waiter.OnAccountTransaction += newTransaction =>
            {
                if (
                    !cts.Task.IsCompleted &&
                    newTransaction.InMessage != null &&
                    newTransaction.InMessage.GetCreatedLt() == messageIdent.Lt &&
                    newTransaction.InMessage.GetHash().Equals(messageIdent.Hash)
                )
                {
                    cts.SetResult(newTransaction);
                }
            };
            await waiter.StartAsync(cancellationToken).ConfigureAwait(false);

            return await cts.Task.ConfigureAwait(false);
        }
    }
    private async Task<Transaction?> SearchInHistory(
        AccountId accountId,
        TransactionIdent lastTransaction,
        TransactionIdent messageIdent,
        CancellationToken cancellationToken
    )
    {
        TransactionsLoader loader = new(Client, accountId, lastTransaction);
        int startIndex = 0;

        while (await loader.LoadNext(cancellationToken).ConfigureAwait(false))
        {
            while (startIndex < loader.Transactions.Count)
            {
                Transaction transaction = loader.Transactions[startIndex];

                if (transaction.Lt < messageIdent.Lt)
                    return null;

                if (
                    transaction.InMessage != null &&
                    transaction.InMessage.GetCreatedLt() == messageIdent.Lt &&
                    transaction.InMessage.GetHash().Equals(messageIdent.Hash)
                )
                {
                    return transaction;
                }

                startIndex++;
            }
        }

        return null;
    }
}