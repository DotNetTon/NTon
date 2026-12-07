using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x6664DE2A, "swap#6664de2a " +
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
    "swap_body:^[" +
    "min_out:Coins " +
    "receiver:MsgAddress " +
    "fwd_gas:Coins " +
    "custom_payload:(Maybe ^Cell) " +
    "refund_fwd_gas:Coins " +
    "refund_payload:(Maybe ^Cell) " +
    "ref_fee:uint16 " +
    "ref_address:MsgAddress" +
    "]" +
    "] " +
    "= InternalMsgBody"
)]
public record PoolV2Swap :
    OpCodeTLBSchema<PoolV2Swap>,
    IDeserializableTLBSchema<PoolV2Swap>,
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
    /// Swap payload.
    /// </summary>
    public required IDexPayload Payload { get; init; }

    /// <inheritdoc/>
    public PoolV2Swap() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PoolV2Swap(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        FromUser = slice.Load<MsgAddress>();
        LeftAmount = new(ref slice);
        RightAmount = new(ref slice);
        Payload = slice.LoadRef<IDexPayload>();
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
    public static PoolV2Swap Deserialize(ref CellSlice slice) => new(ref slice);
}