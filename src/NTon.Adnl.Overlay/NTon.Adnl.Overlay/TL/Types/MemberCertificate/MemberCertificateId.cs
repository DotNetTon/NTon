using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.memberCertificateId " +
    "node:adnl.id.short " +
    "flags:int " +
    "slot:int " +
    "expire_at:int " +
    "= overlay.MemberCertificateId"
)]
public record MemberCertificateId : TLSchema<MemberCertificateId>, IMemberCertificate
{
    public required IdShort Node { get; init; }
    public MemberCertificateFlag Flags { get; init; }
    public int Slot { get; init; }
    public int ExpireAt { get; init; }

    /// <inheritdoc/>
    public MemberCertificateId() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MemberCertificateId(IPublicKey publicKey, MemberCertificateFlag flags, int slot, int expireAt)
    {
        Node = new() { Id = publicKey.GetHash() };
        Flags = flags;
        Slot = slot;
        ExpireAt = expireAt;
    }

    [SetsRequiredMembers]
    public MemberCertificateId(ref TLReader reader)
    {
        Node = new(ref reader);
        Flags = (MemberCertificateFlag)reader.ReadInt32();
        Slot = reader.ReadInt32();
        ExpireAt = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Node.GetPayloadSize(false) + 12;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Node, false);
        writer.Write((int)Flags);
        writer.Write(Slot);
        writer.Write(ExpireAt);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new MemberCertificateId(ref reader);
}