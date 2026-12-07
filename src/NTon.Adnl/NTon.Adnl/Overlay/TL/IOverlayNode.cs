using System.Text.Json.Serialization;
using NTon.Adnl.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Exposes overlay node information.
/// </summary>
public interface IOverlayNode : ISignableTLSchema
{
    public const int MaxTTL = 600; // 10 minutes

    /// <summary>
    /// The hash of a <see cref="Base.TL.Keys.PubOverlay"/>.
    /// </summary>
    [JsonPropertyName("overlay")]
    Hash Overlay { get; }

    /// <summary>
    /// The version (Unix timestamp) of the overlay node information.
    /// </summary>
    [JsonPropertyName("version")]
    int Version { get; }
}