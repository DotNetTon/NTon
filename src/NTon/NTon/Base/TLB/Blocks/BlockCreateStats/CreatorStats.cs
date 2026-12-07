using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("creator_info#4 mc_blocks:Counters shard_blocks:Counters = CreatorStats")]
public record CreatorStats : TLBSchema, IDeserializableTLBSchema<CreatorStats>
{
    internal const byte OpCode = 0x4;

    [JsonPropertyName("mc_blocks")]
    public required Counters McBlocks { get; init; }

    [JsonPropertyName("shard_blocks")]
    public required Counters ShardBlocks { get; init; }

    /// <inheritdoc/>
    public CreatorStats() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CreatorStats(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        McBlocks = new(ref slice);
        ShardBlocks = new(ref slice);
    }
    public override int GetPayloadSize() => 4 + McBlocks.GetPayloadSize() + ShardBlocks.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreSchema(McBlocks);
        builder.StoreSchema(ShardBlocks);
    }
    public static CreatorStats Deserialize(ref CellSlice slice) => new(ref slice);
}