using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;
using NativeUInt128 = System.UInt128;

namespace NTon.TonClient.TonConsole;

public class ValueFlowCoinsConverter<T> : JsonConverter<ValueFlowAmount<T>>
    where T : ICoins, IParsableTonInteger<T, NativeUInt128>
{
    private const char Minus = '-';
    private const byte MinusByte = (byte)Minus;
    public override ValueFlowAmount<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        bool isNegative = false;
        T value;

        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                value = NativeUInt128.Zero;
                break;
            case JsonTokenType.String or JsonTokenType.Number:
            {
                ReadOnlySpan<byte> utf8Text = reader.ValueSpan;

                if (utf8Text.IsEmpty)
                {
                    value = NativeUInt128.Zero;
                }
                else if (utf8Text.StartsWith(MinusByte))
                {
                    isNegative = true;
                    value = NativeUInt128.Parse(utf8Text[1..]);
                }
                else
                {
                    value = NativeUInt128.Parse(utf8Text);
                }

                break;
            }
            default:
                throw new JsonException($"Unsupported token type: {reader.TokenType}");
        }

        return new ValueFlowAmount<T>
        {
            IsNegative = isNegative,
            Value = value
        };
    }
    public override void Write(Utf8JsonWriter writer, ValueFlowAmount<T> value, JsonSerializerOptions options)
        => throw new NotSupportedException();
}