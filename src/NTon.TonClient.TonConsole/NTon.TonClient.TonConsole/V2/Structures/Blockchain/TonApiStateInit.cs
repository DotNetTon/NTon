using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/StateInit</remarks>
public readonly record struct TonApiStateInit
{
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("boc")]
    public ByteArray Boc { get; init; }

    [JsonPropertyName("interfaces")]
    public IReadOnlyList<string> Interfaces { get; init; }
}