using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.certificateId " +
    "overlay_id:int256 " +
    "node:int256 " +
    "expire_at:int " +
    "max_size:int " +
    "= overlay.CertificateId"
)]
public record OverlayCertificateIdV1 :
    TLSchema<OverlayCertificateIdV1>,
    IOverlayCertificateId,
    IDeserializableTLSchema
{
    public Hash OverlayId { get; init; } = Hash.Zero;
    public Hash Node { get; init; } = Hash.Zero;
    public int ExpireAt { get; init; }
    public int MaxSize { get; init; }

    /// <inheritdoc/>
    public OverlayCertificateIdV1() { }

    /// <inheritdoc/>
    public OverlayCertificateIdV1(
        PubOverlay overlayId,
        IPublicKey publicKey,
        int expireAt,
        int maxSize
    )
    {
        OverlayId = overlayId.GetHash();
        Node = publicKey.GetHash();
        ExpireAt = expireAt;
        MaxSize = maxSize;
    }

    /// <inheritdoc/>
    public OverlayCertificateIdV1(ref TLReader reader)
    {
        OverlayId = new(ref reader);
        Node = new(ref reader);
        ExpireAt = reader.ReadInt32();
        MaxSize = reader.ReadInt32();
    }

    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            OverlayId.GetPayloadSize(false) +
            Node.GetPayloadSize(false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(OverlayId, false);
        writer.WriteSchema(Node, false);
        writer.Write(ExpireAt);
        writer.Write(MaxSize);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayCertificateIdV1(ref reader);
}