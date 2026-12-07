using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastPlumtreeSimple " + 
    "flags:int " +
    "timestamp:double " +
    "src:PublicKey " +
    "certificate:overlay.Certificate " +
    "broadcast_id:int256 " +
    "tree_index:int " +
    "data:bytes " +
    "signature:bytes " +
    "= overlay.Broadcast"
)]
public record BroadcastPlumtreeSimple : TLSchema<BroadcastPlumtreeSimple>, IDeserializableTLSchema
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

    [JsonPropertyName("tree_index")]
    public int TreeIndex { get; init; }

    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get; init; } = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public BroadcastPlumtreeSimple() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BroadcastPlumtreeSimple(ref TLReader reader)
    {
        Flags = (BroadcastFlag)reader.ReadInt32();
        Timestamp = reader.ReadDouble();
        Source = reader.ReadSchema<IPublicKey>();
        Certificate = reader.ReadSchema<IOverlayCertificate>();
        BroadcastId = new(ref reader);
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
            Data.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Flags);
        writer.Write(Timestamp);
        writer.WriteSchema(Source, true);
        writer.WriteSchema(Certificate, true);
        writer.WriteSchema(BroadcastId, false);
        writer.Write(TreeIndex);
        writer.WriteSchema(Data, false);
        writer.WriteSchema(Signature, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastPlumtreeSimple(ref reader);
}