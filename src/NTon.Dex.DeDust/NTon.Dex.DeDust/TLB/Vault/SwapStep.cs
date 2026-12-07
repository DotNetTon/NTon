using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// Set of parameters relevant for the specific step.
/// </summary>
[TLBSchema("step#_ " +
    "pool_addr:MsgAddressInt " +
    "params:SwapStepParams " +
    "= SwapStep"
)]
public record SwapStep : TLBSchema, IDeserializableTLBSchema<SwapStep>
{
    /// <summary>
    /// The pool is responsible for swapping assets at this step.
    /// </summary>
    public required MsgAddressInt PoolAddress { get; init; }

    /// <inheritdoc cref="SwapStepParams"/>
    public required SwapStepParams Params { get; init; }

    /// <inheritdoc/>
    public SwapStep() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SwapStep(ref CellSlice slice) : base(ref slice)
    {
        PoolAddress = slice.Load<MsgAddressInt>();
        Params = new(ref slice);
    }
    public override int GetPayloadSize() => PoolAddress.GetPayloadSize() + Params.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(PoolAddress);
        builder.StoreSchema(Params);
    }
    public static SwapStep Deserialize(ref CellSlice slice) => new(ref slice);
}