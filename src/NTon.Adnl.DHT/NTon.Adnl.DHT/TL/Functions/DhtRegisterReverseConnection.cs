using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.registerReverseConnection node:PublicKey ttl:int signature:bytes = dht.Stored")]
public record DhtRegisterReverseConnection :
    TLSchema<DhtRegisterReverseConnection>,
    IDeserializableTLSchema,
    IDhtTLSchema
{
    [JsonPropertyName("node")]
    public required IPublicKey Node { get; init; }

    [JsonPropertyName("ttl")]
    public int TTL { get; init; }

    [JsonPropertyName("signature")]
    public required Ed25519Signature Signature { get; init; }

    /// <inheritdoc/>
    public DhtRegisterReverseConnection() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtRegisterReverseConnection(ref TLReader reader)
    {
        Node = reader.ReadSchema<IPublicKey>();
        TTL = reader.ReadInt32();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Node.GetPayloadSize(true) + 4 + Signature.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Node, true);
        writer.Write(TTL);
        writer.WriteSchema(Signature, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new DhtRegisterReverseConnection(ref reader);
}