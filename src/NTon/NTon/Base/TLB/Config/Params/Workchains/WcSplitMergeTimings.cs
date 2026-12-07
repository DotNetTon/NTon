using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("wc_split_merge_timings#0 " +
    "split_merge_delay:uint32 " +
    "split_merge_interval:uint32 " +
    "min_split_merge_interval:uint32 " +
    "max_split_merge_delay:uint32 " +
    "= WcSplitMergeTimings"
)]
public record WcSplitMergeTimings : TLBSchema, IDeserializableTLBSchema<WcSplitMergeTimings>
{
    public const byte OpCode = 0x0;

    [JsonPropertyName("split_merge_delay")]
    public uint SplitMergeDelay { get; init; }

    [JsonPropertyName("split_merge_interval")]
    public uint SplitMergeInterval { get; init; }

    [JsonPropertyName("min_split_merge_interval")]
    public uint MinSplitMergeInterval { get; init; }

    [JsonPropertyName("max_split_merge_delay")]
    public uint MaxSplitMergeDelay { get; init; }

    /// <inheritdoc/>
    public WcSplitMergeTimings() { }

    /// <inheritdoc/>
    public WcSplitMergeTimings(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        SplitMergeDelay = slice.LoadUInt32();
        SplitMergeInterval = slice.LoadUInt32();
        MinSplitMergeInterval = slice.LoadUInt32();
        MaxSplitMergeDelay = slice.LoadUInt32();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreUInt32(SplitMergeDelay);
        builder.StoreUInt32(SplitMergeInterval);
        builder.StoreUInt32(MinSplitMergeInterval);
        builder.StoreUInt32(MaxSplitMergeDelay);
    }
    public static WcSplitMergeTimings Deserialize(ref CellSlice slice) => new(ref slice);
}