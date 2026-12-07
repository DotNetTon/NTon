using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.message overlay:int256 = overlay.Message")]
public record OverlayMessage : TLSchema<OverlayMessage>, IOverlayMessage
{
    [JsonPropertyName("overlay")]
    public Hash Overlay { get; init; } = Hash.Zero;

    [JsonPropertyName("data")]
    public required ITLSchema Data { get; init; }

    /// <inheritdoc/>
    public OverlayMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OverlayMessage(ref TLReader reader)
    {
        Overlay = new(ref reader);
        Data = TLSchemaMap.Deserialize(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Overlay.GetPayloadSize(false) + Data.GetPayloadSize(true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Overlay, false);
        writer.WriteSchema(Data, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayMessage(ref reader);
}