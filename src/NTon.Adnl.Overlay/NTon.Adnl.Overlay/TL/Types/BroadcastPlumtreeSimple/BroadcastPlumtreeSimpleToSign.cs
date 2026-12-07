using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastPlumtreeSimple.toSign " +
    "id:int256 " +
    "timestamp:double " +
    "tree_index:int " +
    "data_size:int " +
    "data_hash:int256 " +
    "= overlay.broadcastPlumtreeSimple.ToSign" 
)]
public record BroadcastPlumtreeSimpleToSign : TLSchema<BroadcastPlumtreeSimpleToSign>, IDeserializableTLSchema
{
    [JsonPropertyName("id")]
    public Hash Id { get; init; } = Hash.Zero;

    [JsonPropertyName("timestamp")]
    public double Timestamp { get; init; }

    [JsonPropertyName("tree_index")]
    public int TreeIndex { get; init; }

    [JsonPropertyName("data_size")]
    public int DataSize { get; init; }

    [JsonPropertyName("data_hash")]
    public Hash DataHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public BroadcastPlumtreeSimpleToSign() { }

    /// <inheritdoc/>
    public BroadcastPlumtreeSimpleToSign(ref TLReader reader)
    {
        Id = new(ref reader);
        Timestamp = reader.ReadDouble();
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
            16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Timestamp);
        writer.Write(TreeIndex);
        writer.Write(DataSize);
        writer.WriteSchema(DataHash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new BroadcastPlumtreeSimpleToSign(ref reader);
}