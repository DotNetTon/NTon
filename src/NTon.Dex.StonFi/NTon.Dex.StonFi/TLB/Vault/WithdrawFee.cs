using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x354BCDF4, "withdraw_fee#354bcdf4 query_id:uint64 = InternalMsgBody")]
public record WithdrawFee :
    OpCodeTLBSchema<WithdrawFee>,
    IDeserializableTLBSchema<WithdrawFee>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public WithdrawFee() { }

    /// <inheritdoc/>
    public WithdrawFee(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static WithdrawFee Deserialize(ref CellSlice slice) => new(ref slice);
}