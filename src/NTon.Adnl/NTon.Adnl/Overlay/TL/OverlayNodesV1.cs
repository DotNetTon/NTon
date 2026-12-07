using System.Text.Json.Serialization;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a list of overlay nodes version 1.
/// </summary>
[TLSchema("overlay.nodes nodes:(vector overlay.node) = overlay.Nodes")]
public record OverlayNodesV1 : TLSchema<OverlayNodesV1>, IDeserializableTLSchema, IOverlayNodes
{
    public const int MaxNodesCount = 5;

    /// <summary>
    /// The empty list of overlay nodes.
    /// </summary>
    public static OverlayNodesV1 Empty { get; } = new();

    /// <inheritdoc cref="IOverlayNodes.List"/>
    [JsonPropertyName("nodes")]
    public IReadOnlyList<OverlayNodeV1> List { get; }
    IReadOnlyList<IOverlayNode> IOverlayNodes.List => List;

    /// <inheritdoc/>
    public OverlayNodesV1() => List = [];

    /// <inheritdoc/>
    public OverlayNodesV1(IReadOnlyList<OverlayNodeV1> nodes) => List = nodes;

    /// <inheritdoc/>
    public OverlayNodesV1(ref TLReader reader) => List = reader.ReadSchemas<OverlayNodeV1>().AsReadOnly();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(List, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(List, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayNodesV1(ref reader);
}