using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole;

public class BlockIdConverter : JsonConverter<TonNodeBlockId>
{
    public override TonNodeBlockId? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException("Converter cannot read JSON. String is required.");

        string? stringValue = reader.GetString();

        if (string.IsNullOrEmpty(stringValue))
            return null;

        if (!stringValue.StartsWith('(') || !stringValue.EndsWith(')'))
            throw new JsonException($"Incorrect block ID '{stringValue}'. Must be wrapped in brackets '()'.");

        string innerValue = stringValue.Substring(1, stringValue.Length - 2);
        string[] parts = innerValue.Split(BlockIdExtension.Separator);

        if (parts.Length != 3)
            throw new JsonException($"Incorrect block ID '{innerValue}'. Must be 3 numbers separated by symbol '{BlockIdExtension.Separator}'.");

        return new TonNodeBlockId
        {
            Workchain = (Workchain)int.Parse(parts[0], CultureInfo.InvariantCulture),
            Shard = long.Parse(parts[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture),
            SeqNo = uint.Parse(parts[2], CultureInfo.InvariantCulture)
        };
    }
    public override void Write(Utf8JsonWriter writer, TonNodeBlockId? value, JsonSerializerOptions options)
    {
        if (value is null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue(value.ToApiId());
    }
}