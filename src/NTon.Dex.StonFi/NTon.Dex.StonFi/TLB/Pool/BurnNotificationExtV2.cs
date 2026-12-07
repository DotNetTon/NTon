using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x297437CF, "burn_notification_ext#297437cf " +
    "query_id:uint64 " +
    "jetton_amount:Coins " +
    "from_address:MsgAddress " +
    "response_address:MsgAddress " +
    "maybe_custom_payload:(Maybe ^Cell) " +
    "= InternalMsgBody"
)]
public record BurnNotificationExtV2 :
    OpCodeTLBSchema<BurnNotificationExtV2>,
    IDeserializableTLBSchema<BurnNotificationExtV2>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public Coins JettonAmount { get; init; } = Coins.Zero;
    public MsgAddress FromAddress { get; init; } = MsgAddress.None;
    public MsgAddress ResponseAddress { get; init; } = MsgAddress.None;
    public ITLBSchema? CustomPayload { get; init; }

    /// <inheritdoc/>
    public BurnNotificationExtV2() { }

    /// <inheritdoc/>
    public BurnNotificationExtV2(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        JettonAmount = new(ref slice);
        FromAddress = slice.Load<MsgAddress>();
        ResponseAddress = slice.Load<MsgAddress>();
        CustomPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(JettonAmount);
        builder.StoreSchema(FromAddress);
        builder.StoreSchema(ResponseAddress);
        builder.StoreMaybeRef(CustomPayload);
    }
    public static BurnNotificationExtV2 Deserialize(ref CellSlice slice) => new(ref slice);
}