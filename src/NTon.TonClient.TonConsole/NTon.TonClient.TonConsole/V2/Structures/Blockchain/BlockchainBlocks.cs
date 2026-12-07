using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of blockchain blocks.
/// </summary>
/// <remarks>Schema name: #/components/schemas/BlockchainBlocks</remarks>
internal readonly struct BlockchainBlocks
{
    [JsonPropertyName("blocks")]
    public IReadOnlyList<BlockchainBlock> List { get; init; }
}