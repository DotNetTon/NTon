using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastPlumtreeFec " +
    "flags:int " +
    "timestamp:double " +
    "src:PublicKey " +
    "certificate:overlay.Certificate " +
    "full_data_hash:int256 " +
    "full_data_size:int " +
    "part_index:int " +
    "tree_index:int " +
    "data:bytes " +
    "signature:bytes " +
    "= overlay.Broadcast"
)]
public record BroadcastPlumtreeFec : TLSchema<BroadcastPlumtreeFec>, IDeserializableTLSchema
{
    [JsonPropertyName("flags")]
    public BroadcastFlag Flags { get; init; }

    [JsonPropertyName("timestamp")]
    public double Timestamp { get; init; }

    [JsonPropertyName("src")]
    public required IPublicKey Source { get; init; }

    [JsonPropertyName("certificate")]
    public required IOverlayCertificate Certificate { get; init; }

    [JsonPropertyName("broadcast_id")]
    public Hash BroadcastId { get; init; } = Hash.Zero;

    [JsonPropertyName("full_data_hash")]
    public Hash FullDataHash { get; init; } = Hash.Zero;

    [JsonPropertyName("full_data_size")]
    public int FullDataSize { get; init; }

    [JsonPropertyName("part_index")]
    public int PartIndex { get; init; }

    [JsonPropertyName("tree_index")]
    public int TreeIndex { get; init; }

    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get; init; } = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public BroadcastPlumtreeFec() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BroadcastPlumtreeFec(ref TLReader reader)
    {
        Flags = (BroadcastFlag)reader.ReadInt32();
        Timestamp = reader.ReadDouble();
        Source = reader.ReadSchema<IPublicKey>();
        Certificate = reader.ReadSchema<IOverlayCertificate>();
        BroadcastId = new(ref reader);
        FullDataHash = new(ref reader);
        FullDataSize = reader.ReadInt32();
        PartIndex = reader.ReadInt32();
        TreeIndex = reader.ReadInt32();
        Data = new(ref reader);
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Source.GetPayloadSize(true) +
            Certificate.GetPayloadSize(true) +
            BroadcastId.GetPayloadSize(false) +
            FullDataHash.GetPayloadSize(false) +
            Data.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            24;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Flags);
        writer.Write(Timestamp);
        writer.WriteSchema(Source, true);
        writer.WriteSchema(Certificate, true);
        writer.WriteSchema(BroadcastId, false);
        writer.WriteSchema(FullDataHash, false);
        writer.Write(FullDataSize);
        writer.Write(PartIndex);
        writer.Write(TreeIndex);
        writer.WriteSchema(Data, false);
        writer.WriteSchema(Signature, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastPlumtreeFec(ref reader);
}