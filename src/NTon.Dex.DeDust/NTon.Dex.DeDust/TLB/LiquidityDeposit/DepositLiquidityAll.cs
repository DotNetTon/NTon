using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0xB56B9598, "DepositLiquidityAll")]
public record DepositLiquidityAll :
    OpCodeTLBSchema<DepositLiquidityAll>,
    IDeserializableTLBSchema<DepositLiquidityAll>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public Cell Proof { get; init; } = Cell.Empty;

    /// <summary>
    /// Address of the contract that initiated the depositing liquidity.
    /// </summary>
    public required MsgAddressInt SenderAddress { get; init; }
    public Coins MinLpAmount { get; init; } = Coins.Zero;
    public required Asset Asset0 { get; init; }
    public Coins Asset0Amount { get; init; } = Coins.Zero;
    public required Asset Asset1 { get; init; }
    public Coins Asset1Amount { get; init; } = Coins.Zero;

    /// <summary>
    /// Custom payload that will be attached to the fund transfer upon a successful swap.
    /// </summary>
    public ITLBSchema? FulfillPayload { get; init; }

    /// <summary>
    /// Custom payload that will be attached to the fund transfer upon a rejected swap.
    /// </summary>
    public ITLBSchema? RejectPayload { get; init; }

    /// <inheritdoc/>
    public DepositLiquidityAll() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DepositLiquidityAll(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Proof = slice.LoadRef();
        SenderAddress = slice.Load<MsgAddressInt>();
        MinLpAmount = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        Asset0 = innerSlice.Load<Asset>();
        Asset0Amount = new(ref innerSlice);
        Asset1 = innerSlice.Load<Asset>();
        Asset1Amount = new(ref innerSlice);

        innerSlice.EndParse();

        FulfillPayload = slice.LoadMaybeRef<Any>();
        RejectPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreRef(Proof);
        builder.StoreSchema(SenderAddress);
        builder.StoreSchema(MinLpAmount);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(Asset0);
        innerBuilder.StoreSchema(Asset0Amount);
        innerBuilder.StoreSchema(Asset1);
        innerBuilder.StoreSchema(Asset1Amount);

        builder.StoreRef(builder.EndCell());
        builder.StoreMaybeRef(FulfillPayload);
        builder.StoreMaybeRef(RejectPayload);
    }
    public static DepositLiquidityAll Deserialize(ref CellSlice slice) => new(ref slice);
}