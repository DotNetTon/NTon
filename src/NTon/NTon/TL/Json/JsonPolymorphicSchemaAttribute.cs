using System.Text.Json.Serialization;

namespace NTon.TL.Json;

public class JsonPolymorphicSchemaAttribute<T> : JsonConverterAttribute
    where T : IJsonPolymorphicSchema
{
    public override JsonConverter CreateConverter(Type typeToConvert) => new PolymorphicSchemaJsonConverter<T>();
}