using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a TL structure indicating that the DHT value has been not found.
/// </summary>
[TLSchema("dht.valueNotFound nodes:dht.nodes = dht.ValueResult")]
public record DhtValueNotFound : TLSchema<DhtValueNotFound>, IDhtValueResult
{
    /// <summary>
    /// The list of nodes closest to the DHT value key that can have the desired DHT value.
    /// </summary>
    [JsonPropertyName("nodes")]
    public required DhtNodes Nodes { get; init; }

    /// <inheritdoc/>
    public DhtValueNotFound() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtValueNotFound(ref TLReader reader) => Nodes = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Nodes.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Nodes, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtValueNotFound(ref reader);
}