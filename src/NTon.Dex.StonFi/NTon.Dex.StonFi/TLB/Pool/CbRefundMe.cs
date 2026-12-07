using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0xF98E2B8, "cb_refund_me#f98e2b8 " +
     "query_id:uint64 " +
     "tot_am0:Coins " +
     "tot_am1:Coins " +
     "user_address:MsgAddress " +
     "left_maybe_payload:(Maybe ^Cell) " +
     "right_maybe_payload:(Maybe ^Cell) " +
     "= InternalMsgBody"
)]
public record CbRefundMe : OpCodeTLBSchema<CbRefundMe>, IDeserializableTLBSchema<CbRefundMe>, IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Amount of the first Jetton tokens (in basic token units).
    /// </summary>
    public Coins TotalAmount0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of the second Jetton tokens (in basic token units).
    /// </summary>
    public Coins TotalAmount1 { get; init; } = Coins.Zero;

    /// <summary>
    /// Owner's address.
    /// </summary>
    public MsgAddress UserAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Payload used for <see cref="TotalAmount0"/>; can be <see cref="CrossSwap"/>.
    /// </summary>
    public ITLBSchema? LeftPayload { get; init; }

    /// <summary>
    /// Payload used for <see cref="TotalAmount1"/>; can be <see cref="CrossSwap"/>.
    /// </summary>
    public ITLBSchema? RightPayload { get; init; }

    /// <inheritdoc/>
    public CbRefundMe() { }

    /// <inheritdoc/>
    public CbRefundMe(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        TotalAmount0 = new(ref slice);
        TotalAmount1 = new(ref slice);
        UserAddress = slice.Load<MsgAddress>();
        LeftPayload = slice.LoadMaybeRef<Any>();
        RightPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(TotalAmount0);
        builder.StoreSchema(TotalAmount1);
        builder.StoreSchema(UserAddress);
        builder.StoreMaybeRef(LeftPayload);
        builder.StoreMaybeRef(RightPayload);
    }
    public static CbRefundMe Deserialize(ref CellSlice slice) => new(ref slice);
}