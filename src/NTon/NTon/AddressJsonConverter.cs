using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon;

/// <summary>
/// <para>Represents the JSON converter for objects that implements <see cref="IAddress"/> from a string with specified address format.</para>
/// <para>The default encoding is Base64.</para>
/// </summary>
/// <param name="format"><inheritdoc cref="AddressFormat" path="/summary"/></param>
/// <typeparam name="T">The type of convertible object.</typeparam>
public class AddressJsonConverterAttribute<T>(AddressFormat format = AddressFormat.Raw) : JsonConverterAttribute
    where T : IAddress
{
    public override JsonConverter CreateConverter(Type typeToConvert) => new Converter(format);
    public class Converter(AddressFormat format = AddressFormat.Raw) : JsonConverter<T>
    {
        public AddressFormat AddressFormat { get; } = format;
        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? stringValue = reader.GetString();

            if (string.IsNullOrEmpty(stringValue))
                return default;

            return (T)(IAddress)Address.FromString(stringValue);
        }
        public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
            => writer.WriteStringValue(value?.ToString(AddressFormat));
        public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => (T)(IAddress)Address.FromString(reader.GetString() ?? string.Empty);
        public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            => writer.WritePropertyName(value.ToString(AddressFormat.Raw));
    }
}