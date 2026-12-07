using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastPlumtreeUseful " +
    "broadcast_id:int256 " +
    "timestamp:double " +
    "part_index:int " +
    "tree_index:int " +
    "= overlay.Broadcast"
)]
public record BroadcastPlumtreeUseful : TLSchema<BroadcastPlumtreeUseful>, IDeserializableTLSchema
{
    [JsonPropertyName("broadcast_id")]
    public Hash BroadcastId { get; init; } = Hash.Zero;

    [JsonPropertyName("timestamp")]
    public double Timestamp { get; init; }

    [JsonPropertyName("part_index")]
    public int PartIndex { get; init; }

    [JsonPropertyName("tree_index")]
    public int TreeIndex { get; init; }

    /// <inheritdoc/>
    public BroadcastPlumtreeUseful() { }

    /// <inheritdoc/>
    public BroadcastPlumtreeUseful(ref TLReader reader)
    {
        BroadcastId = new(ref reader);
        Timestamp = reader.ReadDouble();
        PartIndex = reader.ReadInt32();
        TreeIndex = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            BroadcastId.GetPayloadSize(false) +
            16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(BroadcastId, false);
        writer.Write(Timestamp);
        writer.Write(PartIndex);
        writer.Write(TreeIndex);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastPlumtreeUseful(ref reader);
}