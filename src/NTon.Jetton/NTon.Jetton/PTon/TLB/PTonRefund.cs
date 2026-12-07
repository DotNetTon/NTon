using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.PTon.TLB;

[TLBSchema(0xAE25D79E, "ton_refund#ae25d79e query_id:uint64 = InternalMsgBody")]
public record PTonRefund : OpCodeTLBSchema<PTonRefund>, IDeserializableTLBSchema<PTonRefund>, IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public PTonRefund() { }

    /// <inheritdoc/>
    public PTonRefund(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static PTonRefund Deserialize(ref CellSlice slice) => new(ref slice);
}