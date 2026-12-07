using System.Text.Json.Serialization;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Exposes a list of overlay nodes.
/// </summary>
public interface IOverlayNodes : ITLSchema
{
    /// <summary>
    /// The overlay nodes.
    /// </summary>
    [JsonPropertyName("nodes")]
    IReadOnlyList<IOverlayNode> List { get; }
}