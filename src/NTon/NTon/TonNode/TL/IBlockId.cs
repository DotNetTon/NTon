using System.Text.Json.Serialization;

namespace NTon.TonNode.TL;

/// <summary>
/// Exposes a TON block identifier.
/// </summary>
public interface IBlockId
{
    /// <summary>
    /// The ID of the workchain where this block belongs.
    /// </summary>
    [JsonPropertyName("workchain")]
    Workchain Workchain { get; init; }

    /// <summary>
    /// The identifier of the shard where this block belongs.
    /// </summary>
    [JsonPropertyName("shard")]
    long Shard { get; init; }

    /// <summary>
    /// The sequence number related to a block.
    /// </summary>
    [JsonPropertyName("seqno")]
    uint SeqNo { get; init; }
}