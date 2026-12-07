using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.plumtreeStatsExchange " +
    "overlay:int256 " +
    "overlay_type:string " +
    "shard:tonNode.shardId " +
    "records:(vector overlay.plumtreeStatsRecord) " +
    "= overlay.PlumtreeStatsExchange"
)]
public record PlumtreeStatsExchange : TLSchema<PlumtreeStatsExchange>, IDeserializableTLSchema
{
    [JsonPropertyName("overlay")]
    public Hash Overlay { get; init; } = Hash.Zero;

    [JsonPropertyName("overlay_type")]
    public ByteArray OverlayType { get; init; } = ByteArray.Empty;

    [JsonPropertyName("shard")]
    public required ShardId Shard { get; init; }

    [JsonPropertyName("records")]
    public required IReadOnlyList<PlumtreeStatsRecord> Records { get; init; }

    /// <inheritdoc/>
    public PlumtreeStatsExchange() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PlumtreeStatsExchange(ref TLReader reader)
    {
        Overlay = new(ref reader);
        OverlayType = new(ref reader);
        Shard = new(ref reader);
        Records = reader.ReadSchemas<PlumtreeStatsRecord>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Overlay.GetPayloadSize(false) +
            OverlayType.GetPayloadSize(false) +
            Shard.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Records, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Overlay, false);
        writer.WriteSchema(OverlayType, false);
        writer.WriteSchema(Shard, false);
        writer.WriteSchemas(Records, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PlumtreeStatsExchange(ref reader);
}