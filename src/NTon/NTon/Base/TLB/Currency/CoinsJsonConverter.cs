using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NativeUInt128 = System.UInt128;

namespace NTon.Base.TLB.Currency;

/// <summary>
/// <para>Represents the JSON converter for Coins objects from a string or number with a specified format.</para>
/// <para>The default format is Nano-coins.</para>
/// </summary>
/// <param name="format"><inheritdoc cref="CoinsFormat" path="/summary"/></param>
/// <typeparam name="T">The type of convertible object.</typeparam>
public class CoinsJsonConverterAttribute<T>(CoinsFormat format = CoinsFormat.Nano) : JsonConverterAttribute
    where T : ICoins, IParsableCoins<T>, IParsableTonInteger<T, NativeUInt128>
{
    public override JsonConverter CreateConverter(Type typeToConvert) => new Converter(format);
    public class Converter(CoinsFormat format = CoinsFormat.Nano) : JsonConverter<T>
    {
        public CoinsFormat CoinsFormat { get; } = format;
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
            => writer.WriteStringValue(value?.ToString(CoinsFormat));
        public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => ParseValue(ref reader);
        public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            => writer.WritePropertyName(value.ToString(CoinsFormat));
        private T ParseValue(ref Utf8JsonReader reader)
        {
            return CoinsFormat switch
            {
                CoinsFormat.Nano => NativeUInt128.Parse(reader.ValueSpan),
                CoinsFormat.Coin => T.FromCoins(decimal.Parse(reader.ValueSpan, CultureInfo.InvariantCulture)),
                _ => throw new NotSupportedException(CoinsFormat.ToString())
            };
        }
    }
}