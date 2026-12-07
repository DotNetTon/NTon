using NTon.Base.TLB;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0x474F86CF, "payout#474f86cf query_id:uint64 payload:(Maybe ^Cell) = InMsgBody")]
public record Payout :
    OpCodeTLBSchema<Payout>,
    IDeserializableTLBSchema<Payout>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public ITLBSchema? Payload { get; init; }

    /// <inheritdoc/>
    public Payout() { }

    /// <inheritdoc/>
    public Payout(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Payload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreMaybeRef(Payload);
    }
    public static Payout Deserialize(ref CellSlice slice) => new(ref slice);
}