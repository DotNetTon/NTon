using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a key description of a <see cref="DhtValue">DHT value</see>.
/// </summary>
[TLSchema("dht.keyDescription " +
    "key:dht.key " +
    "id:PublicKey " +
    "update_rule:dht.UpdateRule " +
    "signature:bytes " +
    "= dht.KeyDescription"
)]
public record DhtKeyDescription : SignableTLSchema<DhtKeyDescription>, IDeserializableTLSchema
{
    /// <summary>
    /// The key of the DHT value.
    /// </summary>
    [JsonPropertyName("key")]
    public required DhtKey Key { get; init; }

    /// <summary>
    /// The update rule of the DHT value.
    /// </summary>
    [JsonPropertyName("update_rule")]
    public required IDhtUpdateRule UpdateRule { get; init; }

    /// <summary>
    /// <para>Indicates that the key description is valid.</para>
    /// <para>
    /// The <see cref="SignableTLSchema{DhtKeyDescription}.Id"/> parameter of this key description and
    /// <see cref="DhtKey.Id"/> parameters will be checked for equality.
    /// </para>
    /// </summary>
    [JsonIgnore]
    public bool IsValid => Id.GetHash().Equals(Key.Id);

    /// <inheritdoc/>
    public DhtKeyDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtKeyDescription(ref TLReader reader)
    {
        Key = new(ref reader);
        Id = reader.ReadSchema<IPublicKey>();
        UpdateRule = reader.ReadSchema<IDhtUpdateRule>();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return base.GetPayloadSize(withOpCode) +
               Key.GetPayloadSize(false) +
               Id.GetPayloadSize(true) +
               UpdateRule.GetPayloadSize(true) +
               Signature.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Key, false);
        writer.WriteSchema(Id, true);
        writer.WriteSchema(UpdateRule, true);
        writer.WriteSchema(Signature, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtKeyDescription(ref reader);
}