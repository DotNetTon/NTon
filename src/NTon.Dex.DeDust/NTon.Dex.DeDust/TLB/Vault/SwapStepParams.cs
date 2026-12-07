using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// Set of extra parameters relevant for a specific step.
/// </summary>
[TLBSchema("step_params#_ " +
    "kind:SwapKind " +
    "limit:Coins " +
    "next:(Maybe ^SwapStep) " +
    "= SwapStepParams"
)]
public record SwapStepParams : TLBSchema, IDeserializableTLBSchema<SwapStepParams>
{
    /// <summary>
    /// Always FALSE.
    /// </summary>
    public bool Kind { get; init; }

    /// <summary>
    /// Minimum output of the swap.
    /// If the actual value is less than specified, the swap will be rejected.
    /// </summary>
    public Coins Limit { get; init; } = Coins.Zero;

    /// <summary>
    /// Reference to the next step.
    /// Can be used for multi-hop swaps.
    /// </summary>
    public SwapStep? Next { get; init; }

    /// <inheritdoc/>
    public SwapStepParams() { }

    /// <inheritdoc/>
    public SwapStepParams(ref CellSlice slice) : base(ref slice)
    {
        Kind = slice.LoadBit();
        Limit = new(ref slice);
        Next = slice.LoadMaybeRef<SwapStep>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(Kind);
        builder.StoreSchema(Limit);
        builder.StoreMaybeRef(Next);
    }
    public static SwapStepParams Deserialize(ref CellSlice slice) => new(ref slice);
}