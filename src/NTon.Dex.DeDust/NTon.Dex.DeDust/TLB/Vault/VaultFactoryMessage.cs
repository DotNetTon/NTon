using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0xF04EC526, "VaultFactoryMessage")]
public record VaultFactoryMessage :
    OpCodeTLBSchema<VaultFactoryMessage>,
    IDeserializableTLBSchema<VaultFactoryMessage>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public Cell Proof { get; init; } = Cell.Empty;

    /// <summary>
    /// Address of the contract that initiated the depositing liquidity.
    /// </summary>
    public required MsgAddressInt SenderAddress { get; init; }
    public required PoolParams PoolParams { get; init; }
    public Coins Asset0TargetBalance { get; init; } = Coins.Zero;
    public Coins Asset1TargetBalance { get; init; } = Coins.Zero;
    public required Asset Asset { get; init; }
    public Coins Amount { get; init; } = Coins.Zero;
    public Coins MinLpAmount { get; init; } = Coins.Zero;
    public ITLBSchema? FulfillPayload { get; init; }
    public ITLBSchema? RejectPayload { get; init; }

    /// <inheritdoc/>
    public VaultFactoryMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public VaultFactoryMessage(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Proof = slice.LoadRef();
        SenderAddress = slice.Load<MsgAddressInt>();
        PoolParams = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        Asset0TargetBalance = new(ref innerSlice);
        Asset1TargetBalance = new(ref innerSlice);
        Asset = innerSlice.Load<Asset>();
        Amount = new(ref innerSlice);
        MinLpAmount = new(ref innerSlice);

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
        builder.StoreSchema(PoolParams);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(Asset0TargetBalance);
        innerBuilder.StoreSchema(Asset1TargetBalance);
        innerBuilder.StoreSchema(Asset);
        innerBuilder.StoreSchema(Amount);
        innerBuilder.StoreSchema(MinLpAmount);

        builder.StoreRef(innerBuilder.EndCell());
        innerBuilder.StoreMaybeRef(FulfillPayload);
        innerBuilder.StoreMaybeRef(RejectPayload);
    }
    public static VaultFactoryMessage Deserialize(ref CellSlice slice) => new(ref slice);
}