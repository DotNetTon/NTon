using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("_ key:Bool max_end_lt:uint64 = KeyMaxLt")]
public record KeyMaxLt : TLBSchema, IDeserializableTLBSchema<KeyMaxLt>
{
    [JsonPropertyName("key")]
    public bool Key { get; init; }

    [JsonPropertyName("max_end_lt")]
    public ulong MaxEndLt { get; init; }

    /// <inheritdoc/>
    public KeyMaxLt() { }

    /// <inheritdoc/>
    public KeyMaxLt(ref CellSlice slice) : base(ref slice)
    {
        Key = slice.LoadBit();
        MaxEndLt = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 65;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(Key);
        builder.StoreUInt64(MaxEndLt);
    }
    public static KeyMaxLt Deserialize(ref CellSlice slice) => new(ref slice);
}