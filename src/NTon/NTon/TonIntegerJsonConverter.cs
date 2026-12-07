using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon;

public class TonIntegerJsonConverter<T, TValue> : JsonConverter<T>
    where T : IParsableTonInteger<T, TValue>
    where TValue : IBinaryInteger<TValue>
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => default,
            JsonTokenType.String or JsonTokenType.Number => ParseValue(ref reader),
            _ => throw new JsonException("Converter cannot read JSON. String or Number is required.")
        };
    }
    public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
        => writer.WriteStringValue(value?.ToString());
    public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => ParseValue(ref reader);
    public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        => writer.WritePropertyName(value.ToString());
    private static T ParseValue(ref Utf8JsonReader reader)
        => T.Parse(reader.ValueSpan, NumberStyles.Integer, null);
}