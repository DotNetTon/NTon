using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiConfigAll
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    [JsonPropertyName("mode")]
    public ConfigInfoMode Mode { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("state_proof")]
    public BoC StateProof { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("config_proof")]
    public BoC ConfigProof { get; init; }
}