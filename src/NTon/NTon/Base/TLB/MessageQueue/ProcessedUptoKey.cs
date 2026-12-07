using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[JsonConverter(typeof(ProcessedUptoKeyJsonConverter))]
[TLBSchema("_ shard:uint64 mc_seqno:uint32 = ProcessedUptoKey")] // not real schema
public record ProcessedUptoKey : TLBSchema, IDeserializableTLBSchema<ProcessedUptoKey>
{
    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    [JsonPropertyName("mc_seqno")]
    public uint MasterchainSeqNo { get; init; }

    /// <inheritdoc/>
    public ProcessedUptoKey() { }

    /// <inheritdoc/>
    public ProcessedUptoKey(ref CellSlice slice) : base(ref slice)
    {
        Shard = slice.LoadInt64();
        MasterchainSeqNo = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 96;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreInt64(Shard);
        builder.StoreUInt32(MasterchainSeqNo);
    }
    public override string ToString() => $"{Shard}_{MasterchainSeqNo}";
    public static ProcessedUptoKey Deserialize(ref CellSlice slice) => new(ref slice);
    private class ProcessedUptoKeyJsonConverter : JsonConverter<ProcessedUptoKey>
    {
        private const char SeparatorChar = '_';
        private const byte SeparatorByte = (byte)SeparatorChar;
        public override ProcessedUptoKey Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => throw new JsonException($"{nameof(ProcessedUptoKey)} is only supported as a dictionary key.");
        public override void Write(Utf8JsonWriter writer, ProcessedUptoKey value, JsonSerializerOptions options)
            => throw new JsonException($"{nameof(ProcessedUptoKey)} is only supported as a dictionary key.");
        public override ProcessedUptoKey ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            ReadOnlySpan<byte> valueSpan = reader.ValueSpan;
            int splitIndex = valueSpan.IndexOf(SeparatorByte);

            return new()
            {
                Shard = long.Parse(valueSpan[..splitIndex]),
                MasterchainSeqNo = uint.Parse(valueSpan[(splitIndex + 1)..])
            };
        }
        public override void WriteAsPropertyName(Utf8JsonWriter writer, ProcessedUptoKey value, JsonSerializerOptions options)
            => writer.WritePropertyName($"{value.Shard}{SeparatorChar}{value.MasterchainSeqNo}");
    }
}