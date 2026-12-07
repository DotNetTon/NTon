using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.TonClient.JsonRpc;

/// <summary>
/// JSON converter for JsonRpcId that handles serialization/deserialization according to JSON-RPC 2.0 specification.
/// </summary>
public class JsonRpcIdConverter : JsonConverter<JsonRpcId>
{
    public override JsonRpcId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => JsonRpcId.Null,
            JsonTokenType.Number => new JsonRpcId(reader.GetInt64()),
            JsonTokenType.String => new JsonRpcId(reader.GetString()!),
            _ => throw new JsonException($"Invalid JSON-RPC ID type: {reader.TokenType}. Expected null, number, or string.")
        };
    }
    public override void Write(Utf8JsonWriter writer, JsonRpcId value, JsonSerializerOptions options)
    {
        if (!value.HasValue)
        {
            // We don't write anything - the JsonIgnoreCondition will handle skipping
            // But we need to handle this for direct serialization scenarios
            return;
        }

        if (value.NumberValue.HasValue)
            writer.WriteNumberValue(value.NumberValue.Value);
        else if (value.StringValue is not null)
            writer.WriteStringValue(value.StringValue);
        else
            throw new JsonException("Invalid JsonRpcId state: HasValue is true but no value is set");
    }
}