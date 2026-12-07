using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

[TLBSchema("_ gas_used:uint32 vm_steps:uint32 = NewBounceComputePhaseInfo")]
public record NewBounceComputePhaseInfo : TLBSchema, IDeserializableTLBSchema<NewBounceComputePhaseInfo>
{
    [JsonPropertyName("gas_used")]
    public uint GasUsed { get; init; }

    [JsonPropertyName("vm_steps")]
    public uint VmSteps { get; init; }

    /// <inheritdoc/>
    public NewBounceComputePhaseInfo() { }

    /// <inheritdoc/>
    public NewBounceComputePhaseInfo(ref CellSlice slice) : base(ref slice)
    {
        GasUsed = slice.LoadUInt32();
        VmSteps = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 64;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(GasUsed);
        builder.StoreUInt32(VmSteps);
    }
    public static NewBounceComputePhaseInfo Deserialize(ref CellSlice slice) => new(ref slice);
}