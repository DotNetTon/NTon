using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.plumtreeStatsDump " +
    "overlay:int256 " +
    "overlay_type:string " +
    "shard:tonNode.shardId " +
    "received_from:int256 " +
    "received_at:double " +
    "records:(vector overlay.plumtreeStatsRecord) " +
    "= overlay.PlumtreeStatsDump"
)]
public record PlumtreeStatsDump : TLSchema<PlumtreeStatsDump>, IDeserializableTLSchema
{
    [JsonPropertyName("overlay")]
    public Hash Overlay { get; init; } = Hash.Zero;

    [JsonPropertyName("overlay_type")]
    public ByteArray OverlayType { get; init; } = ByteArray.Empty;

    [JsonPropertyName("shard")]
    public required ShardId Shard { get; init; }

    [JsonPropertyName("received_from")]
    public Hash ReceivedFrom { get; init; } = Hash.Zero;

    [JsonPropertyName("received_at")]
    public double ReceivedAt { get; init; }

    [JsonPropertyName("records")]
    public required IReadOnlyList<PlumtreeStatsRecord> Records { get; init; }

    /// <inheritdoc/>
    public PlumtreeStatsDump() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PlumtreeStatsDump(ref TLReader reader)
    {
        Overlay = new(ref reader);
        OverlayType = new(ref reader);
        Shard = new(ref reader);
        ReceivedFrom = new(ref reader);
        ReceivedAt = reader.ReadDouble();
        Records = reader.ReadSchemas<PlumtreeStatsRecord>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Overlay.GetPayloadSize(false) +
            OverlayType.GetPayloadSize(false) +
            Shard.GetPayloadSize(false) +
            ReceivedFrom.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Records, false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Overlay, false);
        writer.WriteSchema(OverlayType, false);
        writer.WriteSchema(Shard, false);
        writer.WriteSchema(ReceivedFrom, false);
        writer.Write(ReceivedAt);
        writer.WriteSchemas(Records, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PlumtreeStatsDump(ref reader);
}