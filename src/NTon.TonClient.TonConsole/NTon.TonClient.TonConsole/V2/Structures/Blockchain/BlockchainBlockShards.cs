using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of blockchain block shards.
/// </summary>
/// <remarks>Schema name: #/components/schemas/BlockchainBlockShards</remarks>
internal readonly struct BlockchainBlockShards
{
    [JsonPropertyName("shards")]
    public IReadOnlyList<BlockShard> List { get; init; }
}