using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.TonClient.TonCenter.V2;

public class TvmStackRecordConverter : JsonConverter<ITvmStackRecord>
{
    public override ITvmStackRecord? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException($"Expected start of array, got {reader.TokenType}");

        if (!reader.Read() || reader.TokenType != JsonTokenType.String)
            throw new JsonException($"Expected string for record type, got {reader.TokenType}");

        string? typeString = reader.GetString();

        if (!reader.Read())
            throw new JsonException("Unexpected end of JSON while reading value.");

        ITvmStackRecord? value = typeString switch
        {
            "num" => JsonSerializer.Deserialize<TvmStackNum>(ref reader, options),
            "cell" => JsonSerializer.Deserialize<TvmStackCell>(ref reader, options),
            "list" => JsonSerializer.Deserialize<TvmStackTuple>(ref reader, options),
            _ => throw new NotSupportedException($"Unsupported type {typeString}")
        };

        if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray)
            throw new JsonException($"Expected end of array, got {reader.TokenType}");

        return value;
    }
    public override void Write(Utf8JsonWriter writer, ITvmStackRecord value, JsonSerializerOptions options)
    {
        string type = value.Type switch
        {
            TvmStackRecordType.Cell => "tvm.Cell",
            TvmStackRecordType.Slice => "tvm.Slice",
            _ => value.Type.ToString().ToLowerInvariant()
        };
        object obj = value.Type switch
        {
            TvmStackRecordType.Cell or TvmStackRecordType.Slice => value.Value,
            _ => value
        };

        writer.WriteStartArray();
        writer.WriteStringValue(type);
        JsonSerializer.Serialize(writer, obj, obj.GetType(), options);
        writer.WriteEndArray();
    }
}