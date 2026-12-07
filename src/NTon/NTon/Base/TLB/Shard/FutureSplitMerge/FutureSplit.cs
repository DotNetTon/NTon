using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

[TLBSchema("fsm_split$10 split_utime:uint32 interval:uint32 = FutureSplitMerge")]
public record FutureSplit : FutureSplitMerge
{
    internal const byte OpCode = 0b10;

    [JsonPropertyName("split_utime")]
    public uint SplitUtime { get; init; }

    [JsonPropertyName("interval")]
    public uint Interval { get; init; }

    /// <inheritdoc/>
    public FutureSplit() { }

    /// <inheritdoc/>
    public FutureSplit(ref CellSlice slice) : base(ref slice)
    {
        SplitUtime = slice.LoadUInt32();
        Interval = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 66;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // fsm_split$10
        builder.StoreUInt32(SplitUtime);
        builder.StoreUInt32(Interval);
    }
}