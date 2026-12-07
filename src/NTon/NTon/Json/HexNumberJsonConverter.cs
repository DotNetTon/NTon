using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.Json;

public class HexNumberJsonConverter<T> : JsonConverter<T>
    where T : INumberBase<T>
{
    private const byte Minus = (byte)'-';
    private const byte Zero = (byte)'0';
    private const byte HexChar = (byte)'x';
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => default,
            JsonTokenType.String or JsonTokenType.Number => ConvertFromSpan(reader.ValueSpan),
            _ => throw new JsonException($"Unsupported token type: {reader.TokenType}")
        };
    }
    public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
    {
        if (value is null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue($"0x{value.ToHex()}");
    }
    private static T? ConvertFromSpan(ReadOnlySpan<byte> utf8Text)
    {
        if (utf8Text.Length == 0)
            return default;

        bool isNegative = false;

        if (utf8Text[0] == Minus)
        {
            isNegative = true;
            utf8Text = utf8Text[1..];
        }

        if (utf8Text.Length >= 2 && utf8Text[0] == Zero && utf8Text[1] == HexChar)
            utf8Text = utf8Text[2..];

        T value = T.Parse(utf8Text, NumberStyles.HexNumber, null);

        return isNegative ? checked(-value) : value;
    }
}