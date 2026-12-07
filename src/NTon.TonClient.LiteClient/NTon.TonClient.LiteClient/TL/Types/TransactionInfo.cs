using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Transactions;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.transactionInfo " +
    "id:tonNode.blockIdExt " +
    "proof:bytes " +
    "transaction:bytes " +
    "= liteServer.TransactionInfo"
)]
public record TransactionInfo : TLSchema<TransactionInfo>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public required MerkleBlockProof Proof { get; init; }
    public Transaction? Transaction { get; init; }

    /// <inheritdoc/>
    public TransactionInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TransactionInfo(ref TLReader reader)
    {
        Id = new(ref reader);

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();

        if (bytes.Length == 0)
            throw new ArgumentException($"{nameof(Proof)} of the {nameof(TransactionInfo)} is empty.");

        Proof = new(Cell.FromBoC(bytes));
        Proof.Verify(Id.RootHash);

        bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            Transaction = Cell.FromBoC(bytes).Load<Transaction>();
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TransactionInfo(ref reader);
}