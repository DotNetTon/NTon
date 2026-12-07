using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.queryWithExtra overlay:int256 extra:overlay.messageExtra = True")]
public record OverlayQueryWithExtra : TLSchema<OverlayQueryWithExtra>, IOverlayQuery
{
    [JsonPropertyName("overlay")]
    public Hash Overlay { get; init; } = Hash.Zero;

    [JsonPropertyName("extra")]
    public required OverlayMessageExtra Extra { get; init; }

    [JsonPropertyName("data")]
    public required ITLSchema Data { get; init; }

    /// <inheritdoc/>
    public OverlayQueryWithExtra() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OverlayQueryWithExtra(ref TLReader reader)
    {
        Overlay = new(ref reader);
        Extra = new(ref reader);
        Data = TLSchemaMap.Deserialize(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Overlay.GetPayloadSize(false) +
            Extra.GetPayloadSize(false) +
            Data.GetPayloadSize(true);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Overlay, false);
        writer.WriteSchema(Extra, false);
        writer.WriteSchema(Data, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayQueryWithExtra(ref reader);
}