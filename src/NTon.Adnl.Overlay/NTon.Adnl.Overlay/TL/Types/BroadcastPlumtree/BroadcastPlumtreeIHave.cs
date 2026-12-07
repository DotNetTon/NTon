using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastPlumtreeIHave " +
    "broadcast_id:int256 " +
    "timestamp:double " +
    "part_index:int " +
    "tree_index:int " +
    "src:PublicKey " +
    "certificate:overlay.Certificate " +
    "payload_timestamp:double " +
    "data_size:int " +
    "data_hash:int256 " +
    "signature:bytes " +
    "= overlay.Broadcast"
)]
public record BroadcastPlumtreeIHave : TLSchema<BroadcastPlumtreeIHave>, IDeserializableTLSchema
{
    [JsonPropertyName("broadcast_id")]
    public Hash BroadcastId { get; init; } = Hash.Zero;

    [JsonPropertyName("timestamp")]
    public double Timestamp { get; init; }

    [JsonPropertyName("part_index")]
    public int PartIndex { get; init; }

    [JsonPropertyName("tree_index")]
    public int TreeIndex { get; init; }

    [JsonPropertyName("src")]
    public required IPublicKey Source { get; init; }

    [JsonPropertyName("certificate")]
    public required IOverlayCertificate Certificate { get; init; }

    [JsonPropertyName("payload_timestamp")]
    public double PayloadTimestamp { get; init; }

    [JsonPropertyName("data_size")]
    public int DataSize { get; init; }

    [JsonPropertyName("data_hash")]
    public Hash DataHash { get; init; } = Hash.Zero;

    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get; init; } = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public BroadcastPlumtreeIHave() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BroadcastPlumtreeIHave(ref TLReader reader)
    {
        BroadcastId = new(ref reader);
        Timestamp = reader.ReadDouble();
        PartIndex = reader.ReadInt32();
        TreeIndex = reader.ReadInt32();
        Source = reader.ReadSchema<IPublicKey>();
        Certificate = reader.ReadSchema<IOverlayCertificate>();
        PayloadTimestamp = reader.ReadDouble();
        DataSize = reader.ReadInt32();
        DataHash = new(ref reader);
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            BroadcastId.GetPayloadSize(false) +
            Source.GetPayloadSize(true) +
            Certificate.GetPayloadSize(true) +
            DataHash.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            28;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(BroadcastId, false);
        writer.Write(Timestamp);
        writer.Write(PartIndex);
        writer.Write(TreeIndex);
        writer.WriteSchema(Source, true);
        writer.WriteSchema(Certificate, true);
        writer.Write(PayloadTimestamp);
        writer.Write(DataSize);
        writer.WriteSchema(DataHash, false);
        writer.WriteSchema(Signature, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastPlumtreeIHave(ref reader);
}