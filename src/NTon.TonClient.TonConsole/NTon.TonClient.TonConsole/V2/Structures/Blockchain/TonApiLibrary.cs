using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiLibrary
{
    [JsonPropertyName("public")]
    public bool Public { get; init; }

    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("root")]
    public ByteArray Root { get; init; }
}