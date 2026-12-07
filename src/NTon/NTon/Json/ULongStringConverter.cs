using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.Json;

public class ULongStringConverter : JsonConverter<ulong>
{
    public override ulong Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType == JsonTokenType.String ? ulong.Parse(reader.ValueSpan) : reader.GetUInt64();
    public override void Write(Utf8JsonWriter writer, ulong value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString());
}