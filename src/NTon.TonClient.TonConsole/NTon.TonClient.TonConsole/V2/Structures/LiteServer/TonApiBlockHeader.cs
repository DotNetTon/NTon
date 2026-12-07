using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiBlockHeader
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    [JsonPropertyName("mode")]
    public BlockHeaderMode Mode { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("header_proof")]
    public BoC HeaderProof { get; init; }
}