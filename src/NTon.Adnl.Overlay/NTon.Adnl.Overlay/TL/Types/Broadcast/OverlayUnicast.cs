using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.unicast data:bytes = overlay.Broadcast")]
public record OverlayUnicast : TLSchema<OverlayUnicast>, IDeserializableTLSchema
{
    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public OverlayUnicast() { }

    /// <inheritdoc/>
    public OverlayUnicast(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Data.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayUnicast(ref reader);
}