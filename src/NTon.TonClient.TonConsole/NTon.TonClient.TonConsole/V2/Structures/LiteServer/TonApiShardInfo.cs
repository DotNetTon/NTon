using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A shard info.
/// </summary>
public readonly record struct TonApiShardInfo
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    [JsonPropertyName("shardblk")]
    public TonApiBlockIdExt ShardBlock { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("shard_proof")]
    public BoC ShardProof { get; init; }

    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("shard_descr")]
    public BoC ShardDescr { get; init; }
}