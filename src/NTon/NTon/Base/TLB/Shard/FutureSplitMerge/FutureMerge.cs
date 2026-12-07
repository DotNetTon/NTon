using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

[TLBSchema("fsm_merge$11 merge_utime:uint32 interval:uint32 = FutureSplitMerge")]
public record FutureMerge : FutureSplitMerge
{
    internal const byte OpCode = 0b11;

    [JsonPropertyName("merge_utime")]
    public uint MergeUtime { get; init; }

    [JsonPropertyName("interval")]
    public uint Interval { get; init; }

    /// <inheritdoc/>
    public FutureMerge() { }

    /// <inheritdoc/>
    public FutureMerge(ref CellSlice slice) : base(ref slice)
    {
        MergeUtime = slice.LoadUInt32();
        Interval = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 66;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // fsm_split$11
        builder.StoreUInt32(MergeUtime);
        builder.StoreUInt32(Interval);
    }
}