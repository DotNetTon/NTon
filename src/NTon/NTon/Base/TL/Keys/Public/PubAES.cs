using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Base.TL.Keys;

[TLSchema("pub.aes key:int256 = PublicKey")]
public record PubAES : TLSchema<PubAES>, IPubCipherKey
{
    [JsonPropertyName("key")]
    public Hash Key { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public PubAES() { }

    /// <inheritdoc/>
    public PubAES(ref TLReader reader) => Key = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Key.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Key, false);
    }
    public ReadOnlySpan<byte> AsSpan() => Key.AsSpan();
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PubAES(ref reader);
}