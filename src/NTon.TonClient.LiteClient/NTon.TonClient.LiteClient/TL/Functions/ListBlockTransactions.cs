using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.listBlockTransactions " +
    "id:tonNode.blockIdExt " +
    "mode:# " +
    "count:# " +
    "after:mode.7?liteServer.transactionId3 " +
    "reverse_order:mode.6?true " +
    "want_proof:mode.5?true " +
    "= liteServer.BlockTransactions"
)]
public record ListBlockTransactions : TLSchema<ListBlockTransactions>, ILiteServerRequest<BlockTransactions>
{
    public required TonNodeBlockIdExt Id { get; init; }
    public ListBlockTransactionsMode Mode { get; init; }
    public int Count { get; init; }
    public TransactionId3? After { get; init; }

    /// <inheritdoc/>
    public ListBlockTransactions() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ListBlockTransactions(ref TLReader reader)
    {
        Id = new(ref reader);
        Mode = (ListBlockTransactionsMode)reader.ReadUInt32();
        Count = reader.ReadInt32();

        if ((Mode & ListBlockTransactionsMode.After) != 0)
            After = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            8 +
            ((Mode & ListBlockTransactionsMode.After) != 0 ? ITLSchema.GetPayloadSize(After, false) : 0);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write((uint)Mode);
        writer.Write(Count);

        if ((Mode & ListBlockTransactionsMode.After) != 0)
        {
            if (After == null)
                throw new TLWriterException($"Need to pass the parament {nameof(After)}.", ref writer);

            After.Serialize(ref writer, false);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ListBlockTransactions(ref reader);
}