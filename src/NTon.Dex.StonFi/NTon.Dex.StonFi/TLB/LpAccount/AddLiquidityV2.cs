using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.Jetton.TLB;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x50C6A654, "add_liquidity#50c6a654 " +
    "query_id:uint64 " +
    "new_amount0:Coins " +
    "new_amount1:Coins " +
    "min_lp_out:Coins " +
    "fwd_amount:Coins " +
    "both_positive:uint1 " +
    "to_user:MsgAddress " +
    "custom_payload_cs:(Maybe ^Cell) " +
    "additional_fields:^[" +
    "refund_address:MsgAddress " +
    "excess_address:MsgAddress" +
    "] " +
    "= InternalMsgBody"
)]
public record AddLiquidityV2 :
    OpCodeTLBSchema<AddLiquidityV2>,
    IDeserializableTLBSchema<AddLiquidityV2>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Amount of the first Jetton tokens added (in basic token units).
    /// </summary>
    public Coins NewAmount0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of the second Jetton tokens added (in basic token units).
    /// </summary>
    public Coins NewAmount1 { get; init; } = Coins.Zero;

    /// <summary>
    /// Minimum required amount of received new liquidity tokens (in basic token units).
    /// </summary>
    public Coins MinLpOut { get; init; } = Coins.Zero;

    /// <summary>
    /// Forward amount used to send <see cref="CustomPayload"/> (if present) in <see cref="JettonTransferNotify"/>.
    /// </summary>
    public Coins ForwardAmount { get; init; } = Coins.Zero;

    /// <summary>
    /// Trigger liquidity deposit only if both token amounts are non-zero.
    /// </summary>
    public bool BothPositive { get; init; }

    /// <summary>
    /// Owner of new liquidity tokens.
    /// </summary>
    public MsgAddress ToUser { get; init; } = MsgAddress.None;

    /// <summary>
    /// Payload sent in <see cref="JettonTransferNotify"/> upon receiving tokens.
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <summary>
    /// Address of the owner of LpAccount where tokens will be refunded if liquidity mint wasn't successful.
    /// </summary>
    public MsgAddress RefundAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address where all TON <see cref="Excesses"/> will be sent.
    /// </summary>
    public MsgAddress ExcessAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public AddLiquidityV2() { }

    /// <inheritdoc/>
    public AddLiquidityV2(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        NewAmount0 = new(ref slice);
        NewAmount1 = new(ref slice);
        MinLpOut = new(ref slice);
        ForwardAmount = new(ref slice);
        BothPositive = slice.LoadBit();
        ToUser = slice.Load<MsgAddress>();
        CustomPayload = slice.LoadMaybeRef<Any>();

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        RefundAddress = innerSlice.Load<MsgAddress>();
        ExcessAddress = innerSlice.Load<MsgAddress>();

        innerSlice.EndParse();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(NewAmount0);
        builder.StoreSchema(NewAmount1);
        builder.StoreSchema(MinLpOut);
        builder.StoreSchema(ForwardAmount);
        builder.StoreBit(BothPositive);
        builder.StoreSchema(ToUser);
        builder.StoreMaybeRef(CustomPayload);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(RefundAddress);
        innerBuilder.StoreSchema(ExcessAddress);

        builder.StoreRef(innerBuilder.EndCell());
    }
    public static AddLiquidityV2 Deserialize(ref CellSlice slice) => new(ref slice);
}