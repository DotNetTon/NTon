using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct BlockchainBlockState
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("data")]
    public BoC Data { get; init; }
}