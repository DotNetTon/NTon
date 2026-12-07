using System.Diagnostics.CodeAnalysis;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastFecShort " +
    "src:PublicKey " +
    "certificate:overlay.Certificate " +
    "broadcast_hash:int256 " +
    "part_data_hash:int256 " +
    "seqno:int " +
    "signature:bytes " +
    "= overlay.Broadcast"
)]
public record BroadcastFecShort : TLSchema<BroadcastFecShort>, IDeserializableTLSchema
{
    public required IPublicKey Source { get; init; }
    public required IOverlayCertificate Certificate { get; init; }
    public Hash BroadcastHash { get; init; } = Hash.Zero;
    public Hash PartDataHash { get; init; } = Hash.Zero;
    public int SeqNo { get; init; }
    public required Ed25519Signature Signature { get; init; }

    /// <inheritdoc/>
    public BroadcastFecShort() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BroadcastFecShort(ref TLReader reader)
    {
        Source = reader.ReadSchema<IPublicKey>();
        Certificate = reader.ReadSchema<IOverlayCertificate>();
        BroadcastHash = new(ref reader);
        PartDataHash = new(ref reader);
        SeqNo = reader.ReadInt32();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Source.GetPayloadSize(true) +
            Certificate.GetPayloadSize(true) +
            BroadcastHash.GetPayloadSize(false) +
            PartDataHash.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Source, true);
        writer.WriteSchema(Certificate, true);
        writer.WriteSchema(BroadcastHash, false);
        writer.WriteSchema(PartDataHash, false);
        writer.Write(SeqNo);
        writer.WriteSchema(Signature, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastFecShort(ref reader);
}