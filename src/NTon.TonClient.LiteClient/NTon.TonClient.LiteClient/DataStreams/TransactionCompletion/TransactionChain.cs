using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.LiteClient.DataStreams;

public class TransactionChain
{
    public Transaction Transaction { get; }
    public IReadOnlyList<TransactionChain> Next { get; }

    private readonly List<TransactionChain> _next = [];
    public TransactionChain(Transaction transaction)
    {
        Transaction = transaction;
        Next = _next.AsReadOnly();
    }
    internal TransactionChain AddNextTransaction(Transaction transaction)
    {
        TransactionChain transactionChain = new(transaction);

        lock (_next)
            _next.Add(transactionChain);

        return transactionChain;
    }
}