using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

public class MessageAnyJsonConverter : JsonConverter<ITLBSchema>
{
    public override ITLBSchema? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => JsonSerializer.Deserialize<Any>(ref reader, options);
    public override void Write(Utf8JsonWriter writer, ITLBSchema value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, value.GetType(), options);
}