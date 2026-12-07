using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Transactions;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.blockTransactionsExt " +
    "id:tonNode.blockIdExt " +
    "req_count:# " +
    "incomplete:Bool " +
    "transactions:bytes " +
    "proof:bytes " +
    "= liteServer.BlockTransactionsExt"
)]
public record BlockTransactionsExt : TLSchema<BlockTransactionsExt>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public int ReqCount { get; init; }
    public bool Incomplete { get; init; }
    public required IReadOnlyList<Transaction> Transactions { get; init; }
    public MerkleBlockProof? Proof { get; init; }

    /// <inheritdoc/>
    public BlockTransactionsExt() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockTransactionsExt(ref TLReader reader)
    {
        Id = new(ref reader);
        ReqCount = reader.ReadInt32();
        Incomplete = reader.ReadBool();

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();
        Transaction[] transactions;

        if (bytes.Length > 0)
        {
            BoC boc = new(bytes);
            transactions = new Transaction[boc.RootCells.Count];

            for (int i = 0; i < transactions.Length; i++)
                transactions[i] = boc.RootCells[i].Load<Transaction>();
        }
        else
        {
            transactions = [];
        }

        Transactions = transactions.AsReadOnly();

        bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            Proof = new(Cell.FromBoC(bytes));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return base.GetPayloadSize(withOpCode);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockTransactionsExt(ref reader);
}