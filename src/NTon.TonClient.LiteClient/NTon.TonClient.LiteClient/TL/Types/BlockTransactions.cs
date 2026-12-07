using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.blockTransactions " +
    "id:tonNode.blockIdExt " +
    "req_count:# " +
    "incomplete:Bool " +
    "ids:(vector liteServer.transactionId) " +
    "proof:bytes " +
    "= liteServer.BlockTransactions"
)]
public record BlockTransactions : TLSchema<BlockTransactions>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public int ReqCount { get; init; }
    public bool Incomplete { get; init; }
    public required IReadOnlyList<TransactionId> Ids { get; init; }
    public MerkleBlockProof? Proof { get; init; }

    /// <inheritdoc/>
    public BlockTransactions() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockTransactions(ref TLReader reader)
    {
        Id = new(ref reader);
        ReqCount = reader.ReadInt32();
        Incomplete = reader.ReadBool();
        Ids = reader.ReadSchemas<TransactionId>().AsReadOnly();

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();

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
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockTransactions(ref reader);
}