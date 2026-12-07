using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastPlumtreeFec.id " +
    "flags:int " +
    "full_data_hash:int256 " +
    "full_data_size:int " +
    "part_size:int " +
    "= overlay.broadcastPlumtreeFec.Id"
)]
public record BroadcastPlumtreeFecId : TLSchema<BroadcastPlumtreeFecId>, IDeserializableTLSchema
{
    [JsonPropertyName("flags")]
    public BroadcastFlag Flags { get; init; }

    [JsonPropertyName("full_data_hash")]
    public Hash FullDataHash { get; init; } = Hash.Zero;

    [JsonPropertyName("full_data_size")]
    public int FullDataSize { get; init; }

    [JsonPropertyName("part_size")]
    public int PartSize { get; init; }

    /// <inheritdoc/>
    public BroadcastPlumtreeFecId() { }

    /// <inheritdoc/>
    public BroadcastPlumtreeFecId(ref TLReader reader)
    {
        Flags = (BroadcastFlag)reader.ReadInt32();
        FullDataHash = new(ref reader);
        FullDataSize = reader.ReadInt32();
        PartSize = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + FullDataHash.GetPayloadSize(false) + 12;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Flags);
        writer.WriteSchema(FullDataHash, false);
        writer.Write(FullDataSize);
        writer.Write(PartSize);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastPlumtreeFecId(ref reader);
}