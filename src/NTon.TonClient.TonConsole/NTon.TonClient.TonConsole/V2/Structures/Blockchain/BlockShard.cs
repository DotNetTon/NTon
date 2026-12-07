using System.Text.Json.Serialization;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A blockchain block shard.
/// </summary>
public readonly record struct BlockShard
{
    [JsonPropertyName("last_known_block")]
    public BlockchainBlock LastKnownBlock { get; init; }

    [JsonConverter(typeof(BlockIdConverter))]
    [JsonPropertyName("last_known_block_id")]
    public TonNodeBlockId LastKnownBlockId { get; init; }
}