using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.query node:dht.node = True")]
public record DhtQuery : TLSchema<DhtQuery>, IDeserializableTLSchema, IDhtTLSchema
{
    [JsonPropertyName("node")]
    public required DhtNode Node { get; init; }

    [JsonPropertyName("data")]
    public required ITLSchema Data { get; init; }

    /// <inheritdoc/>
    public DhtQuery() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtQuery(ref TLReader reader)
    {
        Node = new(ref reader);
        Data = TLSchemaMap.Deserialize(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Node.GetPayloadSize(false) + Data.GetPayloadSize(true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Node, false);
        writer.WriteSchema(Data, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtQuery(ref reader);
}