using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A raw account state.
/// </summary>
public readonly record struct RawAccountState
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("proof")]
    public BoC Proof { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("shard_proof")]
    public BoC ShardProof { get; init; }

    [JsonPropertyName("shardblk")]
    public TonApiBlockIdExt ShardBlock { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("state")]
    public BoC? State { get; init; }
}