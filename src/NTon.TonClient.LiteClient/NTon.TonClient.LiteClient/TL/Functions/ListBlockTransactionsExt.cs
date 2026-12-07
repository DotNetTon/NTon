using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.listBlockTransactionsExt " +
    "id:tonNode.blockIdExt " +
    "mode:# " +
    "count:# " +
    "after:mode.7?liteServer.transactionId3 " +
    "reverse_order:mode.6?true " +
    "want_proof:mode.5?true " +
    "= liteServer.BlockTransactionsExt"
)]
public record ListBlockTransactionsExt : TLSchema<ListBlockTransactionsExt>, ILiteServerRequest<BlockTransactionsExt>
{
    public required TonNodeBlockIdExt Id { get; init; }
    public ListBlockTransactionsExtMode Mode { get; init; }
    public int Count { get; init; }
    public TransactionId3? After { get; init; }

    /// <inheritdoc/>
    public ListBlockTransactionsExt() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ListBlockTransactionsExt(ref TLReader reader)
    {
        Id = new(ref reader);
        Mode = (ListBlockTransactionsExtMode)reader.ReadUInt32();
        Count = reader.ReadInt32();

        if ((Mode & ListBlockTransactionsExtMode.After) != 0)
            After = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            8 +
            ((Mode & ListBlockTransactionsExtMode.After) != 0 ? ITLSchema.GetPayloadSize(After, false) : 0);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write((uint)Mode);
        writer.Write(Count);

        if ((Mode & ListBlockTransactionsExtMode.After) != 0)
        {
            if (After == null)
                throw new TLWriterException($"Need to pass the parament {nameof(After)}.", ref writer);

            After.Serialize(ref writer, false);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ListBlockTransactionsExt(ref reader);
}