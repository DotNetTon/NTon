using NTon.Base.TLB;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x132B9A2C, "refund_me#132b9a2c " +
    "query_id:uint64 " +
    "left_maybe_payload:(Maybe ^Cell) " +
    "right_maybe_payload:(Maybe ^Cell) " +
    "= InternalMsgBody"
)]
public record RefundMe : OpCodeTLBSchema<RefundMe>, IDeserializableTLBSchema<RefundMe>, IQuerySchema
{
    public ulong QueryId { get; init; }
    public ITLBSchema? LeftPayload { get; init; }
    public ITLBSchema? RightPayload { get; init; }

    /// <inheritdoc/>
    public RefundMe() { }

    /// <inheritdoc/>
    public RefundMe(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        LeftPayload = slice.LoadMaybeRef<Any>();
        RightPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreMaybeRef(LeftPayload);
        builder.StoreMaybeRef(RightPayload);
    }
    public static RefundMe Deserialize(ref CellSlice slice) => new(ref slice);
}