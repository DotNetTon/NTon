using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Base.TL.Keys;

[TLSchema("pk.overlay name:bytes = PrivateKey")]
public record PkOverlay : TLSchema<PkOverlay>, IPrivateKey
{
    [JsonPropertyName("name")]
    public Hash Name { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public PkOverlay() { }

    /// <inheritdoc/>
    public PkOverlay(ref TLReader reader) => Name = new(reader.ReadTLArray());
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + TLArray.GetSize(Hash.BytesSize);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteTLArray(Name.AsSpan());
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PkOverlay(ref reader);
}