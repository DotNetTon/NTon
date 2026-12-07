using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0xEA06185D, "swap#ea06185d " +
    "query_id:uint64 " +
    "amount:Coins " +
    "_:SwapStep " +
    "swap_params:^SwapParams " +
    "= InMsgBody"
)]
public record NativeVaultSwap :
    OpCodeTLBSchema<NativeVaultSwap>,
    IDeserializableTLBSchema<NativeVaultSwap>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// TON amount for the swap.
    /// </summary>
    public Grams Amount { get; init; } = Grams.Zero;

    /// <inheritdoc cref="SwapStep"/>
    public required SwapStep Step { get; init; }

    /// <inheritdoc cref="SwapParams"/>
    public required SwapParams Params { get; init; }

    /// <inheritdoc/>
    public NativeVaultSwap() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NativeVaultSwap(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount = new(ref slice);
        Step = new(ref slice);
        Params = slice.LoadRef<SwapParams>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Amount);
        builder.StoreSchema(Step);
        builder.StoreRefSchema(Params);
    }
    public static NativeVaultSwap Deserialize(ref CellSlice slice) => new(ref slice);
}