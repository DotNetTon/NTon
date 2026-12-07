using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represent a list of DHT nodes.
/// </summary>
[TLSchema("dht.nodes nodes:(vector dht.node) = dht.Nodes")]
public record DhtNodes : TLSchema<DhtNodes>, IDeserializableTLSchema
{
    /// <summary>
    /// The empty list of DHT nodes.
    /// </summary>
    public static DhtNodes Empty { get; } = new() { List = [] };

    /// <summary>
    /// The DHT nodes.
    /// </summary>
    [JsonPropertyName("nodes")]
    public required IReadOnlyList<DhtNode> List { get; init; }

    /// <inheritdoc/>
    public DhtNodes() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtNodes(ref TLReader reader) => List = reader.ReadSchemas<DhtNode>().AsReadOnly();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(List, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(List, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtNodes(ref reader);
}