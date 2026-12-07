using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x2100C922, "vault_pay_to#2100c922 " +
    "query_id:uint64 " +
    "amount_out:Coins " +
    "token_address:MsgAddress " +
    "to_address:MsgAddress " +
    "= InternalMsgBody"
)]
public record VaultV2PayTo :
    OpCodeTLBSchema<VaultV2PayTo>,
    IDeserializableTLBSchema<VaultV2PayTo>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Amount of the Jetton token (in basic token units).
    /// </summary>
    public Coins AmountOut { get; init; } = Coins.Zero;

    /// <summary>
    /// The address of the Router's wallet of the Jetton.
    /// </summary>
    public MsgAddress TokenAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address of a receiver.
    /// </summary>
    public MsgAddress ToAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public VaultV2PayTo() { }

    /// <inheritdoc/>
    public VaultV2PayTo(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        AmountOut = new(ref slice);
        TokenAddress = slice.Load<MsgAddress>();
        ToAddress = slice.Load<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(AmountOut);
        builder.StoreSchema(TokenAddress);
        builder.StoreSchema(ToAddress);
    }
    public static VaultV2PayTo Deserialize(ref CellSlice slice) => new(ref slice);
}