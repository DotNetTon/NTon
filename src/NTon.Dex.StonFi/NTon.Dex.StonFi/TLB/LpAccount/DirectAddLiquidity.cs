using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.Jetton.TLB;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0xFF8BFC6, "direct_add_liquidity#ff8bfc6 " +
     "query_id:uint64 " +
     "am0:Coins " +
     "am1:Coins " +
     "min_lp_out:Coins " +
     "fwd_amount:Coins " +
     "to_user:MsgAddress " +
     "custom_payload_cs:(Maybe ^Cell) " +
     "additional_fields:^[" +
     "refund_address:MsgAddress " +
     "excess_address:MsgAddress" +
     "] " +
     "= InternalMsgBody"
)]
public record DirectAddLiquidity :
    OpCodeTLBSchema<DirectAddLiquidity>,
    IDeserializableTLBSchema<DirectAddLiquidity>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Amount of the first Jetton tokens(in basic token units).
    /// </summary>
    public Coins Amount0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of the second Jetton tokens (in basic token units).
    /// </summary>
    public Coins Amount1 { get; init; } = Coins.Zero;

    /// <summary>
    /// Minimum amount of received liquidity tokens (in basic token units).
    /// </summary>
    public Coins MinLpOut { get; init; } = Coins.Zero;

    /// <summary>
    /// Forward amount used to send <see cref="CustomPayload"/> (if present) in <see cref="JettonTransferNotify"/>.
    /// </summary>
    public Coins ForwardAmount { get; init; } = Coins.Zero;

    /// <summary>
    /// Owner of new liquidity tokens.
    /// </summary>
    public MsgAddress ToUser { get; init; } = MsgAddress.None;

    /// <summary>
    /// Payload sent in <see cref="JettonTransferNotify"/> upon receiving tokens.
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <summary>
    /// Address of the owner of <see cref="StonFiLpAccount"/> where tokens will be refunded if liquidity mint wasn't successful.
    /// </summary>
    public MsgAddress RefundAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address where all TON <see cref="Excesses"/> will be sent.
    /// </summary>
    public MsgAddress ExcessAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public DirectAddLiquidity() { }

    /// <inheritdoc/>
    public DirectAddLiquidity(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount0 = new(ref slice);
        Amount1 = new(ref slice);
        MinLpOut = new(ref slice);
        ForwardAmount = new(ref slice);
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
        builder.StoreSchema(Amount0);
        builder.StoreSchema(Amount1);
        builder.StoreSchema(MinLpOut);
        builder.StoreSchema(ForwardAmount);
        builder.StoreSchema(ToUser);
        builder.StoreMaybeRef(CustomPayload);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(RefundAddress);
        innerBuilder.StoreSchema(ExcessAddress);

        builder.StoreRef(innerBuilder.EndCell());
    }
    public static DirectAddLiquidity Deserialize(ref CellSlice slice) => new(ref slice);
}