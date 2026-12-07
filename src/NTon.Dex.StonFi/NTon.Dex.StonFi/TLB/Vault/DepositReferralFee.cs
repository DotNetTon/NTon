using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

/// <summary>
/// Increase ref fee tracker for the user.
/// </summary>
/// <seealso href="https://docs.ston.fi/docs/developer-section/api-reference-v2/vault#deposit_ref_fee-0x0490f09b"/>
[TLBSchema(0x490F09B, "deposit_ref_fee#490f09b " +
     "query_id:uint64 " +
     "jetton_amount:Coins " +
     "excesses_address:MsgAddress " +
     "= InternalMsgBody"
)]
public record DepositReferralFee :
    OpCodeTLBSchema<DepositReferralFee>,
    IDeserializableTLBSchema<DepositReferralFee>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Amount of the tokens.
    /// </summary>
    public Coins JettonAmount { get; init; } = Coins.Zero;

    /// <summary>
    /// Address where TON <see cref="Excesses"/> will be sent.
    /// </summary>
    public MsgAddress ExcessesAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public DepositReferralFee() { }

    /// <inheritdoc/>
    public DepositReferralFee(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        JettonAmount = new(ref slice);
        ExcessesAddress = slice.Load<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(JettonAmount);
        builder.StoreSchema(ExcessesAddress);
    }
    public static DepositReferralFee Deserialize(ref CellSlice slice) => new(ref slice);
}