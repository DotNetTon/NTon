using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x37C096DF, "provide_lp#37c096df " +
    "query_id:uint64 " +
    "from_user:MsgAddress " +
    "left_amount:Coins " +
    "right_amount:Coins " +
    "dex_payload:^[" +
    "transferred_op:uint32 " +
    "token_wallet1:MsgAddress " +
    "refund_address:MsgAddress " +
    "excesses_address:MsgAddress " +
    "tx_deadline:uint64 " +
    "provide_lp_body:^[" +
    "min_lp_out:Coins " +
    "to_address:MsgAddress " +
    "both_positive:uint1 " +
    "fwd_amount:Coins " +
    "custom_payload:(Maybe ^Cell)" +
    "]" +
    "] " +
    "= InternalMsgBody"
)]
public record PoolV2ProvideLiquidity :
    OpCodeTLBSchema<PoolV2ProvideLiquidity>,
    IDeserializableTLBSchema<PoolV2ProvideLiquidity>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// User address.
    /// </summary>
    public MsgAddress FromUser { get; init; } = MsgAddress.None;

    /// <summary>
    /// Amount of incoming first token.
    /// </summary>
    public Coins LeftAmount { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of incoming second token.
    /// </summary>
    public Coins RightAmount { get; init; } = Coins.Zero;

    /// <summary>
    /// Provide liquidity payload.
    /// </summary>
    public required RouterV2ProvideLiquidity Payload { get; init; }

    /// <inheritdoc/>
    public PoolV2ProvideLiquidity() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PoolV2ProvideLiquidity(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        FromUser = slice.Load<MsgAddress>();
        LeftAmount = new(ref slice);
        RightAmount = new(ref slice);
        Payload = slice.LoadRef<RouterV2ProvideLiquidity>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(FromUser);
        builder.StoreSchema(LeftAmount);
        builder.StoreSchema(RightAmount);
        builder.StoreRefSchema(Payload);
    }
    public static PoolV2ProvideLiquidity Deserialize(ref CellSlice slice) => new(ref slice);
}