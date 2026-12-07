using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.plumtreeStatsPush record:overlay.plumtreeStatsRecord = overlay.Broadcast")]
public record PlumtreeStatsPush : TLSchema<PlumtreeStatsPush>, IDeserializableTLSchema
{
    [JsonPropertyName("record")]
    public required PlumtreeStatsRecord Record { get; init; }

    /// <inheritdoc/>
    public PlumtreeStatsPush() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PlumtreeStatsPush(ref TLReader reader) => Record = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Record.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Record, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PlumtreeStatsPush(ref reader);
}