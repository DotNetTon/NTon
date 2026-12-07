using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("block_create_stats#17 counters:(HashmapE 256 CreatorStats) = BlockCreateStats")]
public record BlockCreateStatsDef : BlockCreateStats
{
    internal const byte OpCode = 0x17;

    [JsonPropertyName("counters")]
    public CreatorStatsCounters Counters { get; init; } = CreatorStatsCounters.Empty;

    /// <inheritdoc/>
    public BlockCreateStatsDef() { }

    /// <inheritdoc/>
    internal BlockCreateStatsDef(ref CellSlice slice) : base(ref slice)
        => Counters = new(ref slice);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Counters);
    }
}