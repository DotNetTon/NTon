using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.Jetton.TLB;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x6ECD527, "cb_add_liquidity#6ecd527 " +
     "query_id:uint64 " +
     "tot_am0:Coins " +
     "tot_am1:Coins " +
     "user_address:MsgAddress " +
     "min_lp_out:Coins " +
     "fwd_amount:Coins " +
     "custom_payload_cs:(Maybe ^Cell) " +
     "additional_fields:^[" +
     "to_user_address:MsgAddress " +
     "refund_address:MsgAddress " +
     "excess_address:MsgAddress" +
     "] " +
     "= InternalMsgBody"
)]
public record CbAddLiquidityV2 :
    OpCodeTLBSchema<CbAddLiquidityV2>,
    IDeserializableTLBSchema<CbAddLiquidityV2>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Amount of the first Jetton tokens added(in basic token units).
    /// </summary>
    public Coins TotalAmount0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of the second Jetton tokens added (in basic token units).
    /// </summary>
    public Coins TotalAmount1 { get; init; } = Coins.Zero;

    /// <summary>
    /// Owner's address.
    /// </summary>
    public MsgAddress UserAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Minimum required amount of received new liquidity tokens (in basic token units).
    /// </summary>
    public Coins MinLpOut { get; init; } = Coins.Zero;

    /// <summary>
    /// Forward amount used to send <see cref="CustomPayload"/> (if present) in <see cref="JettonTransferNotify"/>.
    /// </summary>
    public Coins ForwardAmount { get; init; } = Coins.Zero;

    /// <summary>
    /// Payload sent in <see cref="JettonTransferNotify"/> upon receiving tokens.
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <summary>
    /// Owner of new liquidity tokens.
    /// </summary>
    public MsgAddress ToUserAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address of the owner of LpAccount where tokens will be refunded if liquidity mint wasn't successful.
    /// </summary>
    public MsgAddress RefundAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address where all TON <see cref="Excesses"/> will be sent.
    /// </summary>
    public MsgAddress ExcessAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public CbAddLiquidityV2() { }

    /// <inheritdoc/>
    public CbAddLiquidityV2(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        TotalAmount0 = new(ref slice);
        TotalAmount1 = new(ref slice);
        UserAddress = slice.Load<MsgAddress>();
        MinLpOut = new(ref slice);
        ForwardAmount = new(ref slice);
        CustomPayload = slice.LoadMaybeRef<Any>();

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        ToUserAddress = innerSlice.Load<MsgAddress>();
        RefundAddress = innerSlice.Load<MsgAddress>();
        ExcessAddress = innerSlice.Load<MsgAddress>();

        innerSlice.EndParse();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(TotalAmount0);
        builder.StoreSchema(TotalAmount1);
        builder.StoreSchema(UserAddress);
        builder.StoreSchema(MinLpOut);
        builder.StoreSchema(ForwardAmount);
        builder.StoreMaybeRef(CustomPayload);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(ToUserAddress);
        innerBuilder.StoreSchema(RefundAddress);
        innerBuilder.StoreSchema(ExcessAddress);

        builder.StoreRef(innerBuilder.EndCell());
    }
    public static CbAddLiquidityV2 Deserialize(ref CellSlice slice) => new(ref slice);
}