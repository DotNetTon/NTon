using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.Utils;

/// <summary>
/// <para>Represents the JSON converter for bytes convertible objects from a string with specified encoding.</para>
/// <para>The default encoding is Base64.</para>
/// </summary>
/// <param name="encoding"><inheritdoc cref="BytesEncoding" path="/summary"/></param>
/// <typeparam name="T">The type of convertible object.</typeparam>
public class BytesJsonConverterAttribute<T>(BytesEncoding encoding = BytesEncoding.Base64) : JsonConverterAttribute
    where T : IBytesConvertible<T>
{
    public override JsonConverter CreateConverter(Type typeToConvert) => new Converter(encoding);
    public class Converter(BytesEncoding encoding = BytesEncoding.Base64) : JsonConverter<T>
    {
        /// <summary>
        /// Gets the encoding format used for serialization.
        /// </summary>
        public BytesEncoding Encoding { get; } = encoding;
        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? stringValue = reader.GetString();

            if (string.IsNullOrEmpty(stringValue))
                return default;

            return T.FromString(stringValue, Encoding);
        }
        public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
            }
            else
            {
                // WriteRawValue writes the string as-is without escaping.
                // This preserves the original Base64 format (keeps '+' and '/' characters)
                writer.WriteRawValue($"\"{value.ToString(Encoding)}\"");
            }
        }
        public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => T.FromString(reader.GetString() ?? string.Empty, Encoding);
        public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            => writer.WritePropertyName(value.ToString(Encoding));
    }
}