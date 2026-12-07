using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Base.TL.Keys;

[TLSchema("pk.ed25519 key:int256 = PrivateKey")]
public record PkED25519 : TLSchema<PkED25519>, IPkCipherKey
{
    [JsonPropertyName("key")]
    public Hash Key { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public PkED25519() { }

    /// <inheritdoc/>
    public PkED25519(ref TLReader reader) => Key = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Key.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Key, false);
    }
    public ReadOnlySpan<byte> AsSpan() => Key.AsSpan();
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PkED25519(ref reader);
}