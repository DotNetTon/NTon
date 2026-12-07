using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.Json;
using NTon.TLB;

namespace NTon.Base.TLB;

public class RefJsonConverterAttribute : JsonConverterAttribute
{
    private static JsonConverter? _converter;
    public override JsonConverter CreateConverter(Type typeToConvert)
        => _converter ??= new GenericTypeConverterFactory(typeof(Ref<>), typeof(Converter<>));
    public class Converter<T> : JsonConverter<Ref<T>>
        where T : IDeserializableTLBSchema<T>
    {
        public override Ref<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            T value = JsonSerializer.Deserialize<T>(ref reader, options) ?? throw new JsonException("Value is null");

            return new Ref<T>(value);
        }
        public override void Write(Utf8JsonWriter writer, Ref<T> value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(writer, value.Value, options);
    }
}