using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("block_create_stats_ext#34 counters:(HashmapAugE 256 CreatorStats uint32) = BlockCreateStats")]
public record BlockCreateStatsExt : BlockCreateStats
{
    internal const byte OpCode = 0x34;

    [JsonPropertyName("counters")]
    public CreatorStatsCountersExt Counters { get; } = CreatorStatsCountersExt.Empty;

    /// <inheritdoc/>
    public BlockCreateStatsExt() { }

    /// <inheritdoc/>
    internal BlockCreateStatsExt(ref CellSlice slice) : base(ref slice)
        => Counters = new(ref slice);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Counters);
    }
}