using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("counters#_ last_updated:uint32 total:uint64 cnt2048:uint64 cnt65536:uint64 = Counters")]
public record Counters : TLBSchema, IDeserializableTLBSchema<Counters>
{
    [JsonPropertyName("last_updated")]
    public uint LastUpdated { get; init; }

    [JsonPropertyName("total")]
    public ulong Total { get; init; }

    [JsonPropertyName("cnt2048")]
    public ulong Cnt2048 { get; init; }

    [JsonPropertyName("cnt65536")]
    public ulong Cnt65536 { get; init; }

    /// <inheritdoc/>
    public Counters() { }

    /// <inheritdoc/>
    public Counters(ref CellSlice slice) : base(ref slice)
    {
        LastUpdated = slice.LoadUInt32();
        Total = slice.LoadUInt64();
        Cnt2048 = slice.LoadUInt64();
        Cnt65536 = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 224;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(LastUpdated);
        builder.StoreUInt64(Total);
        builder.StoreUInt64(Cnt2048);
        builder.StoreUInt64(Cnt65536);
    }
    public static Counters Deserialize(ref CellSlice slice) => new(ref slice);
}