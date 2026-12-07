using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.Utils;

namespace NTon.Base.TLB.Shard;

[JsonConverter(typeof(ShardIdentFullJsonConverter))]
[TLBSchema("_ workchain:int32 shard:uint64 = ShardIdentFull")] // not real schema
public record ShardIdentFull : TLBSchema, IDeserializableTLBSchema<ShardIdentFull>
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    /// <inheritdoc/>
    public ShardIdentFull() { }

    /// <inheritdoc/>
    public ShardIdentFull(ref CellSlice slice) : base(ref slice)
    {
        Workchain = (Workchain)slice.LoadInt32();
        Shard = slice.LoadInt64();
    }
    public override int GetPayloadSize() => 96;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreInt32((int)Workchain);
        builder.StoreInt64(Shard);
    }
    public static ShardIdentFull Deserialize(ref CellSlice slice) => new(ref slice);
    private class ShardIdentFullJsonConverter : JsonConverter<ShardIdentFull>
    {
        private const char SeparatorChar = '_';
        private const byte SeparatorByte = (byte)SeparatorChar;
        public override ShardIdentFull Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => throw new JsonException($"{nameof(ShardIdentFull)} is only supported as a dictionary key.");
        public override void Write(Utf8JsonWriter writer, ShardIdentFull value, JsonSerializerOptions options)
            => throw new JsonException($"{nameof(ShardIdentFull)} is only supported as a dictionary key.");
        public override ShardIdentFull ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            ReadOnlySpan<byte> valueSpan = reader.ValueSpan;
            int splitIndex = valueSpan.IndexOf(SeparatorByte);

            return new()
            {
                Workchain = (Workchain)int.Parse(valueSpan[..splitIndex]),
                Shard = long.Parse(valueSpan[(splitIndex + 1)..], NumberStyles.HexNumber)
            };
        }
        public override void WriteAsPropertyName(Utf8JsonWriter writer, ShardIdentFull value, JsonSerializerOptions options)
            => writer.WritePropertyName($"{(int)value.Workchain}{SeparatorChar}{value.Shard.ToHex()}");
    }
}