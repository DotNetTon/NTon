using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a TL structure indicating that the DHT value has been found.
/// </summary>
[TLSchema("dht.valueFound value:dht.Value = dht.ValueResult")]
public record DhtValueFound : TLSchema<DhtValueFound>, IDhtValueResult
{
    /// <summary>
    /// The found DHT value.
    /// </summary>
    [JsonPropertyName("value")]
    public required DhtValue Value { get; init; }

    /// <inheritdoc/>
    public DhtValueFound() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtValueFound(ref TLReader reader) => Value = reader.ReadSchema<DhtValue>();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Value.GetPayloadSize(true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Value, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtValueFound(ref reader);
}