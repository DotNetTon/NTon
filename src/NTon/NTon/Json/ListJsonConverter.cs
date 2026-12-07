using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.Json;

public abstract class ListJsonConverter<T> : JsonConverter<IReadOnlyList<T>>
{
    protected abstract JsonConverter<T> ItemConverter { get; }
    private static readonly Type TypeToConvert =  typeof(T);
    public override IReadOnlyList<T>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("Expected array");

        List<T> list = [];

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
                break;

            T? item = ItemConverter.Read(ref reader, TypeToConvert, options);

            if (item is not null)
                list.Add(item);
        }

        return list.AsReadOnly();
    }
    public override void Write(Utf8JsonWriter writer, IReadOnlyList<T>? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
        }
        else
        {
            writer.WriteStartArray();

            for (int i = 0, count = value.Count; i < count; i++)
                ItemConverter.Write(writer, value[i], options);

            writer.WriteEndArray();
        }
    }
}