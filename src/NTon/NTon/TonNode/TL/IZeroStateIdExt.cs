using System.Text.Json.Serialization;

namespace NTon.TonNode.TL;

/// <summary>
/// Exposes a TON zero state block identifier.
/// </summary>
public interface IZeroStateIdExt
{
    /// <inheritdoc cref="IBlockIdExt.Workchain"/>
    [JsonPropertyName("workchain")]
    Workchain Workchain { get; init; }

    /// <inheritdoc cref="IBlockIdExt.RootHash"/>
    [JsonPropertyName("root_hash")]
    Hash RootHash { get; init; }

    /// <inheritdoc cref="IBlockIdExt.FileHash"/>
    [JsonPropertyName("file_hash")]
    Hash FileHash { get; init; }
}