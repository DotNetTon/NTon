using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Query;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0xD55E4686, "deposit_liquidity#d55e4686 " +
    "query_id:uint64 " +
    "amount:Coins " +
    "pool_params:PoolParams " +
    "min_lp_amount:Coins " +
    "asset0_target_balance:Coins " +
    "asset1_target_balance:Coins " +
    "fulfill_payload:(Maybe ^Cell) " +
    "reject_payload:(Maybe ^Cell) " +
    "= InMsgBody"
)]
public record NativeDepositLiquidity :
    OpCodeTLBSchema<NativeDepositLiquidity>,
    IDeserializableTLBSchema<NativeDepositLiquidity>,
    IQuerySchema
{
    public required ulong QueryId { get; init; }

    /// <summary>
    /// TON amount.
    /// </summary>
    public Grams Amount { get; init; } = Grams.Zero;
    public required PoolParams PoolParams { get; init; }
    public Coins MinLpAmount { get; init; } = Coins.Zero;
    public Coins Asset0TargetBalance { get; init; } = Coins.Zero;
    public Coins Asset1TargetBalance { get; init; } = Coins.Zero;
    public ITLBSchema? FulfillPayload { get; init; }
    public ITLBSchema? RejectPayload { get; init; }

    /// <inheritdoc/>
    public NativeDepositLiquidity() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NativeDepositLiquidity(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount = new(ref slice);
        PoolParams = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        MinLpAmount = new(ref innerSlice);
        Asset0TargetBalance = new(ref innerSlice);
        Asset1TargetBalance = new(ref innerSlice);

        innerSlice.EndParse();

        FulfillPayload = slice.LoadMaybeRef<Any>();
        RejectPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Amount);
        builder.StoreSchema(PoolParams);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(MinLpAmount);
        innerBuilder.StoreSchema(Asset0TargetBalance);
        innerBuilder.StoreSchema(Asset1TargetBalance);

        builder.StoreRef(innerBuilder.EndCell());
        builder.StoreMaybeRef(FulfillPayload);
        builder.StoreMaybeRef(RejectPayload);
    }
    public static NativeDepositLiquidity Deserialize(ref CellSlice slice) => new(ref slice);
}