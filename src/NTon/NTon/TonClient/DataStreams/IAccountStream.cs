using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.DataStreams;

public interface IAccountStream : IDataStream
{
    IAddress Address { get; }
    TransactionIdent? LastTransaction { get; }
    bool AccountTransactionsEnabled { get; set; }
    bool AccountStateEnabled { get; set; }
    delegate void AccountTransactionEvent(Transaction transaction);
    event AccountTransactionEvent OnAccountTransaction;
    delegate void AccountStateEvent(ShardAccount shardAccount);
    event AccountStateEvent OnAccountState;
}