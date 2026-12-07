using NTon.Base.TLB;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0x166CEDEE, "cancel_deposit#166cedee " +
    "query_id:uint64 " +
    "payload:(Maybe ^Cell) " +
    "= InMsgBody"
)]
public record CancelPendingDeposits :
    OpCodeTLBSchema<CancelPendingDeposits>,
    IDeserializableTLBSchema<CancelPendingDeposits>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Custom payload that will be attached to the funds transfer to the user.
    /// </summary>
    public ITLBSchema? Payload { get; init; }

    /// <inheritdoc/>
    public CancelPendingDeposits() { }

    /// <inheritdoc/>
    public CancelPendingDeposits(ref CellSlice slice) : base(ref slice)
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
    public static CancelPendingDeposits Deserialize(ref CellSlice slice) => new(ref slice);
}