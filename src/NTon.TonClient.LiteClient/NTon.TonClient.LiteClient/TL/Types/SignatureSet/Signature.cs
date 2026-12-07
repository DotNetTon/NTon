using System.Diagnostics.CodeAnalysis;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.signature node_id_short:int256 signature:bytes = liteServer.Signature")]
public record Signature : TLSchema<Signature>, ILiteServerResponse
{
    public Hash NodeIdShort { get; init; } = Hash.Zero;
    public required Ed25519Signature Value { get; init; }

    /// <inheritdoc/>
    public Signature() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public Signature(ref TLReader reader)
    {
        NodeIdShort = new(ref reader);
        Value = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            NodeIdShort.GetPayloadSize(false) +
            Value.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(NodeIdShort, false);
        writer.WriteSchema(Value, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new Signature(ref reader);
}