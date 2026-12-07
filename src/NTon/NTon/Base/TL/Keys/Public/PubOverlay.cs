using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Base.TL.Keys;

[TLSchema("pub.overlay name:bytes = PublicKey")]
public record PubOverlay : TLSchema<PubOverlay>, IPublicKey
{
    /// <summary>
    /// The hash of the overlay ID.
    /// </summary>
    [JsonPropertyName("name")]
    public Hash Name { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public PubOverlay() { }

    /// <inheritdoc/>
    public PubOverlay(ref TLReader reader) => Name = new(reader.ReadTLArray());
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + TLArray.GetSize(Hash.BytesSize);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteTLArray(Name.AsSpan());
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PubOverlay(ref reader);
}