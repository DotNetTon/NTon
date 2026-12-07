using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.TL.Json;

/// <summary>
/// Provides polymorphic JSON serialization and deserialization for types implementing <see cref="IJsonPolymorphicSchema"/>.
/// </summary>
/// <typeparam name="T">The polymorphic type that implements <see cref="IJsonPolymorphicSchema"/>.</typeparam>
public class PolymorphicSchemaJsonConverter<T> : JsonConverter<T>
    where T : IJsonPolymorphicSchema
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected start of object.");

        Utf8JsonReader readerCopy = reader;
        ReadOnlySpan<byte> discriminatorName = JsonPolymorphicSchemaDiscriminator.NameUtf8;

        while (readerCopy.Read())
        {
            if (readerCopy.TokenType == JsonTokenType.PropertyName)
            {
                if (readerCopy.ValueSpan.SequenceEqual(discriminatorName))
                {
                    if (!readerCopy.Read())
                        throw new JsonException("Unexpected end of JSON while reading discriminator.");

                    if (readerCopy.TokenType != JsonTokenType.String)
                        throw new JsonException("Expected string value for discriminator.");

                    Type targetType = T.ResolveType(readerCopy.GetString() ?? string.Empty);

                    return (T?)JsonSerializer.Deserialize(ref reader, targetType, options);
                }

                readerCopy.Skip();
            }

            if (readerCopy.TokenType == JsonTokenType.EndObject)
                break;
        }

        throw new JsonException($"Missing discriminator property '{JsonPolymorphicSchemaDiscriminator.Name}'.");
    }
    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, value.GetType(), options);
}
