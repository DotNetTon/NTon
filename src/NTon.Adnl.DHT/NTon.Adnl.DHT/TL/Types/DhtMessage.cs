using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.message node:dht.node = dht.Message")]
public record DhtMessage : TLSchema<DhtMessage>, IDeserializableTLSchema
{
    [JsonPropertyName("node")]
    public required DhtNode Node { get; init; }

    /// <inheritdoc/>
    public DhtMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtMessage(ref TLReader reader) => Node = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Node.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Node, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtMessage(ref reader);
}