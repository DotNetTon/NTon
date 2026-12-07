using System.Text.Json.Serialization;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/InitStateRaw</remarks>
public readonly record struct TonApiZeroStateIdExt : IZeroStateIdExt
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; }
}