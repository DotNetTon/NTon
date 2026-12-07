using System.Text.Json.Serialization;
using NTon.Crypto.Ed25519;
using NTon.TL;
using Ed25519Core = Org.BouncyCastle.Math.EC.Rfc8032.Ed25519;

namespace NTon.Base.TL.Keys;

[TLSchema("pub.ed25519 key:int256 = PublicKey")]
public record PubED25519 : TLSchema<PubED25519>, IPubCipherKey
{
    [JsonPropertyName("key")]
    public Hash Key { get; init; } = Hash.Zero;

    [JsonIgnore]
    public Ed25519Core.PublicPoint PublicPoint => field ??= Ed25519KeyPair.GetPublicPoint(Key.AsSpan());

    /// <inheritdoc/>
    public PubED25519() { }

    /// <inheritdoc/>
    public PubED25519(ref TLReader reader) => Key = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Key.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Key, false);
    }
    public ReadOnlySpan<byte> AsSpan() => Key.AsSpan();
    public override int GetHashCode() => Key.GetHashCode();
    public virtual bool Equals(PubED25519? other) => other is not null && Key.Equals(other.Key);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PubED25519(ref reader);
}