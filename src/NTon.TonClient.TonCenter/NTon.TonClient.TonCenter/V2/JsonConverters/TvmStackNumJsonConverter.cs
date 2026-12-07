using System.Text.Json;
using System.Text.Json.Serialization;
using MissingValues;
using NTon.Json;

namespace NTon.TonClient.TonCenter.V2;

public class TvmStackNumJsonConverter : JsonConverter<TvmStackNum>
{
    private static readonly HexNumberJsonConverter<Int256> NumberConverter = new();
    public override TvmStackNum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => new() { Value = NumberConverter.Read(ref reader, typeof(Int256), options) };
    public override void Write(Utf8JsonWriter writer, TvmStackNum value, JsonSerializerOptions options)
        => NumberConverter.Write(writer, value.Value, options);
}