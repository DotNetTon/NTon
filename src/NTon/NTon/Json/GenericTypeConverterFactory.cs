using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.Json;

public class GenericTypeConverterFactory(Type convertTo, Type converterType) : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == convertTo;
    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        Type[] innerTypes = typeToConvert.GetGenericArguments();
        Type type = converterType.MakeGenericType(innerTypes);

        return (JsonConverter?)Activator.CreateInstance(type);
    }
}