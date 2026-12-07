using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastPlumtreeFec.toSign " +
    "id:int256 " +
    "timestamp:double " +
    "part_index:int " +
    "tree_index:int " +
    "data_size:int " +
    "data_hash:int256 " +
    "= overlay.broadcastPlumtreeFec.ToSign"
)]
public record BroadcastPlumtreeFecToSign : TLSchema<BroadcastPlumtreeFecToSign>, IDeserializableTLSchema
{
    [JsonPropertyName("id")]
    public Hash Id { get; init; } = Hash.Zero;

    [JsonPropertyName("timestamp")]
    public double Timestamp { get; init; }

    [JsonPropertyName("part_index")]
    public int PartIndex { get; init; }

    [JsonPropertyName("tree_index")]
    public int TreeIndex { get; init; }

    [JsonPropertyName("data_size")]
    public int DataSize { get; init; }

    [JsonPropertyName("data_hash")]
    public Hash DataHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public BroadcastPlumtreeFecToSign() { }

    /// <inheritdoc/>
    public BroadcastPlumtreeFecToSign(ref TLReader reader)
    {
        Id = new(ref reader);
        Timestamp = reader.ReadDouble();
        PartIndex = reader.ReadInt32();
        TreeIndex = reader.ReadInt32();
        DataSize = reader.ReadInt32();
        DataHash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            DataHash.GetPayloadSize(false) +
            20;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Timestamp);
        writer.Write(PartIndex);
        writer.Write(TreeIndex);
        writer.Write(DataSize);
        writer.WriteSchema(DataHash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new BroadcastPlumtreeFecToSign(ref reader);
}