using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.LiteClient.Tests.Mocks;

public record TransactionMock : Transaction
{
    public Hash Hash { get; set; } = Hash.Zero;

    [SetsRequiredMembers]
    public TransactionMock()
    {
        StateUpdate = new();
        Description = null!;
    }

    [SetsRequiredMembers]
    public TransactionMock(TransactionIdent transactionIdent) : this()
    {
        Hash = transactionIdent.Hash;
        Lt = transactionIdent.Lt;
    }
    public override Hash GetHash(bool useSourceCell = true) => Hash;
}