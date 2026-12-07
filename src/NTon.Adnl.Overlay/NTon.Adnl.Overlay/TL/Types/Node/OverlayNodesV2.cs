using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a list of overlay nodes version 2.
/// </summary>
[TLSchema("overlay.nodesV2 nodes:(vector overlay.nodeV2) = overlay.NodesV2")]
public record OverlayNodesV2 : TLSchema<OverlayNodesV2>, IDeserializableTLSchema, IOverlayNodes
{
    /// <summary>
    /// The empty list of overlay nodes.
    /// </summary>
    public static OverlayNodesV2 Empty { get; } = new();

    /// <inheritdoc cref="IOverlayNodes.List"/>
    [JsonPropertyName("nodes")]
    public IReadOnlyList<OverlayNodeV2> List { get; }
    IReadOnlyList<IOverlayNode> IOverlayNodes.List => List;

    /// <inheritdoc/>
    public OverlayNodesV2() => List = [];

    /// <inheritdoc/>
    public OverlayNodesV2(IReadOnlyList<OverlayNodeV2> nodes) => List = nodes;

    /// <inheritdoc/>
    public OverlayNodesV2(ref TLReader reader) => List = reader.ReadSchemas<OverlayNodeV2>().AsReadOnly();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(List, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(List, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayNodesV2(ref reader);
}