using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiShardsInfo
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("proof")]
    public BoC Proof { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("data")]
    public BoC Data { get; init; }
}