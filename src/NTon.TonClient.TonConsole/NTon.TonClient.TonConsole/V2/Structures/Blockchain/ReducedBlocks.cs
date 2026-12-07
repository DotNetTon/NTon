using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The blockchain reduced blocks.
/// </summary>
/// <remarks>Schema name: #/components/schemas/ReducedBlocks</remarks>
internal readonly struct ReducedBlocks
{
    [JsonPropertyName("blocks")]
    public IReadOnlyList<ReducedBlock> List { get; init; }
}