using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// These parameters set limits on the block, upon reaching which the block is finalized and the callback
/// of the remaining messages (if any) is carried over to the next block.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-22-and-23-block-limits"/>
[TLBSchema("config_mc_block_limits#_ BlockLimits = ConfigParam 22")]
public record ConfigMcBlockLimits : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigMcBlockLimits>
{
    public static int Key => 22;
    public required BlockLimits Value { get; init; }

    /// <inheritdoc/>
    public ConfigMcBlockLimits() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigMcBlockLimits(ref CellSlice slice) : base(ref slice) => Value = slice.Load<BlockLimits>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static ConfigMcBlockLimits Deserialize(ref CellSlice slice) => new(ref slice);
}