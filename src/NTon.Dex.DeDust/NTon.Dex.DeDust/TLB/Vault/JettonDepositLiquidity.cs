using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0x40E108D6, "deposit_liquidity#40e108d6 " +
    "pool_params:PoolParams " +
    "min_lp_amount:Coins " +
    "asset0_target_balance:Coins " +
    "asset1_target_balance:Coins " +
    "fulfill_payload:(Maybe ^Cell) " +
    "reject_payload:(Maybe ^Cell) " +
    "= ForwardPayload"
)]
public record JettonDepositLiquidity :
    OpCodeTLBSchema<JettonDepositLiquidity>,
    IDeserializableTLBSchema<JettonDepositLiquidity>
{
    public required PoolParams PoolParams { get; init; }
    public Coins MinLpAmount { get; init; } = Coins.Zero;
    public Coins Asset0TargetBalance { get; init; } = Coins.Zero;
    public Coins Asset1TargetBalance { get; init; } = Coins.Zero;
    public ITLBSchema? FulfillPayload { get; init; }
    public ITLBSchema? RejectPayload { get; init; }

    /// <inheritdoc/>
    public JettonDepositLiquidity() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public JettonDepositLiquidity(ref CellSlice slice) : base(ref slice)
    {
        PoolParams = new(ref slice);
        MinLpAmount = new(ref slice);
        Asset0TargetBalance = new(ref slice);
        Asset1TargetBalance = new(ref slice);
        FulfillPayload = slice.LoadMaybeRef<Any>();
        RejectPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreSchema(PoolParams);
        builder.StoreSchema(MinLpAmount);
        builder.StoreSchema(Asset0TargetBalance);
        builder.StoreSchema(Asset1TargetBalance);
        builder.StoreMaybeRef(FulfillPayload);
        builder.StoreMaybeRef(RejectPayload);
    }
    public static JettonDepositLiquidity Deserialize(ref CellSlice slice) => new(ref slice);
}