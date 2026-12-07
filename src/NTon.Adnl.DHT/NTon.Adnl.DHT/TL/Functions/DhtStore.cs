using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.store value:dht.value = dht.Stored")]
public record DhtStore : TLSchema<DhtStore>, IDeserializableTLSchema, IDhtTLSchema
{
    [JsonPropertyName("value")]
    public required DhtValue Value { get; init; }

    /// <inheritdoc/>
    public DhtStore() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtStore(ref TLReader reader) => Value = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Value.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Value, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtStore(ref reader);
}