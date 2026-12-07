using System.Text.Json.Serialization;

namespace NTon.TonNode.TL;

/// <summary>
/// Exposes an extended TON block identifier.
/// </summary>
public interface IBlockIdExt : IBlockId
{
    /// <summary>
    /// The root hash of the block.
    /// <para>The cell's hash of the serialized block.</para>
    /// </summary>
    [JsonPropertyName("root_hash")]
    Hash RootHash { get; init; }

    /// <summary>
    /// The file hash of the block.
    /// <para>The file's SHA256 hash of the serialized block.</para>
    /// </summary>
    [JsonPropertyName("file_hash")]
    Hash FileHash { get; init; }
}