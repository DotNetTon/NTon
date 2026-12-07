using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[JsonConverter(typeof(OutMsgQueueKeyJsonConverter))]
[TLBSchema("_ workchain:int32 account_id_prefix:int64 message_hash:bits256 = OutMsgQueueKey")] // not real schema
public record OutMsgQueueKey : TLBSchema, IDeserializableTLBSchema<OutMsgQueueKey>
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [JsonPropertyName("account_id_prefix")]
    public long AccountIdPrefix { get; init; }

    [JsonPropertyName("message_hash")]
    public Hash MessageHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public OutMsgQueueKey() { }

    /// <inheritdoc/>
    public OutMsgQueueKey(ref CellSlice slice) : base(ref slice)
    {
        Workchain = (Workchain)slice.LoadInt32();
        AccountIdPrefix = slice.LoadInt64();
        MessageHash = new(ref slice);
    }
    public override int GetPayloadSize() => 352;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreInt32((int)Workchain);
        builder.StoreInt64(AccountIdPrefix);
        builder.StoreSchema(MessageHash);
    }
    public override string ToString() => $"{(int)Workchain}_{AccountIdPrefix}_{MessageHash}";
    public static OutMsgQueueKey Deserialize(ref CellSlice slice) => new(ref slice);
    private class OutMsgQueueKeyJsonConverter : JsonConverter<OutMsgQueueKey>
    {
        private const char SeparatorChar = '_';
        private const byte SeparatorByte = (byte)SeparatorChar;
        public override OutMsgQueueKey Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => throw new JsonException($"{nameof(OutMsgQueueKey)} is only supported as a dictionary key.");
        public override void Write(Utf8JsonWriter writer, OutMsgQueueKey value, JsonSerializerOptions options)
            => throw new JsonException($"{nameof(OutMsgQueueKey)} is only supported as a dictionary key.");
        public override OutMsgQueueKey ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            ReadOnlySpan<byte> valueSpan1 = reader.ValueSpan;
            int splitIndex1 = valueSpan1.IndexOf(SeparatorByte);
            ReadOnlySpan<byte> valueSpan2 = valueSpan1[(splitIndex1 + 1)..];
            int splitIndex2 = valueSpan2.IndexOf(SeparatorByte);

            return new()
            {
                Workchain = (Workchain)int.Parse(valueSpan1[..splitIndex1]),
                AccountIdPrefix = long.Parse(valueSpan2[..splitIndex2]),
                MessageHash = Hash.FromHex(Encoding.UTF8.GetString(valueSpan2[(splitIndex2 + 1)..]))
            };
        }
        public override void WriteAsPropertyName(Utf8JsonWriter writer, OutMsgQueueKey value, JsonSerializerOptions options)
            => writer.WritePropertyName(
                $"{(int)value.Workchain}{SeparatorChar}{value.AccountIdPrefix}{SeparatorChar}{value.MessageHash}"
            );
    }
}