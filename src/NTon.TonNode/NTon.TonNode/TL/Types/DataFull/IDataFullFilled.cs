using System.Text.Json.Serialization;

namespace NTon.TonNode.TL;

/// <summary>
/// Exposes a response with a full block data.
/// </summary>
public interface IDataFullFilled : IDataFull
{
    /// <summary>
    /// The block ID.
    /// </summary>
    [JsonPropertyName("id")]
    TonNodeBlockIdExt Id { get; }

    /// <summary>
    /// The block proof.
    /// </summary>
    /// <remarks>
    /// Uses a byte array to reduce a <see cref="NTon.TLB.Cells.Bag.BoC"/> deserialization overhead
    /// when executing parallel requests in the <see cref="BlockDownloader"/>.
    /// </remarks>
    [JsonPropertyName("proof")]
    ByteArray Proof { get; }

    /// <summary>
    /// The block data.
    /// </summary>
    /// <remarks>
    /// Uses a byte array to reduce a <see cref="NTon.TLB.Cells.Bag.BoC"/> deserialization overhead
    /// when executing parallel requests in the <see cref="BlockDownloader"/>.
    /// </remarks>
    [JsonPropertyName("block")]
    ByteArray Block { get; }

    /// <summary>
    /// Is a link proof?
    /// </summary>
    [JsonPropertyName("is_link")]
    bool IsLink { get; }
}