using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.certificateIdV2 " +
    "overlay_id:int256 " +
    "node:int256 " +
    "expire_at:int " +
    "max_size:int " +
    "flags:int " +
    "= overlay.CertificateId"
)]
public record OverlayCertificateIdV2 :
    TLSchema<OverlayCertificateIdV2>,
    IOverlayCertificateId,
    IDeserializableTLSchema
{
    public Hash OverlayId { get; init; } = Hash.Zero;
    public Hash Node { get; init; } = Hash.Zero;
    public int ExpireAt { get; init; }
    public int MaxSize { get; init; }

    /// <inheritdoc cref="OverlayCertificateV2.Flags"/>
    public OverlayCertificateFlag Flags { get; init; }

    /// <inheritdoc/>
    public OverlayCertificateIdV2() { }

    /// <inheritdoc/>
    public OverlayCertificateIdV2(
        PubOverlay overlayId,
        IPublicKey publicKey,
        int expireAt,
        int maxSize,
        OverlayCertificateFlag flags
    )
    {
        OverlayId = overlayId.GetHash();
        Node = publicKey.GetHash();
        ExpireAt = expireAt;
        MaxSize = maxSize;
        Flags = flags;
    }

    /// <inheritdoc/>
    public OverlayCertificateIdV2(ref TLReader reader)
    {
        OverlayId = new(ref reader);
        Node = new(ref reader);
        ExpireAt = reader.ReadInt32();
        MaxSize = reader.ReadInt32();
        Flags = (OverlayCertificateFlag)reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            OverlayId.GetPayloadSize(false) +
            Node.GetPayloadSize(false) +
            12;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(OverlayId, false);
        writer.WriteSchema(Node, false);
        writer.Write(ExpireAt);
        writer.Write(MaxSize);
        writer.Write((int)Flags);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayCertificateIdV2(ref reader);
}