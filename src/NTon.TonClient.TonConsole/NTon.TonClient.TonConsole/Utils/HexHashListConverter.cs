using System.Text.Json.Serialization;
using NTon.Json;
using NTon.Utils;

namespace NTon.TonClient.TonConsole;

public class HexHashListConverter : ListJsonConverter<Hash>
{
    protected override JsonConverter<Hash> ItemConverter { get; }
        = new BytesJsonConverterAttribute<Hash>.Converter(BytesEncoding.Hex);
}