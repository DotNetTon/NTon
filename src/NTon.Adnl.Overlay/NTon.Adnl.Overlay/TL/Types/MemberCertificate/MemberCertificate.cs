using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.Crypto;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.memberCertificate " +
    "issued_by:PublicKey " +
    "flags:int " +
    "slot:int " +
    "expire_at:int " +
    "signature:bytes " +
    "= overlay.MemberCertificate"
)]
public record MemberCertificate : TLSchema<MemberCertificate>, IMemberCertificate
{
    [JsonPropertyName("issued_by")]
    public required IPublicKey IssuedBy { get; init; }

    [JsonPropertyName("flags")]
    public MemberCertificateFlag Flags { get; init; }

    [JsonPropertyName("slot")]
    public int Slot { get; init; }

    [JsonPropertyName("expire_at")]
    public int ExpireAt { get; init; }

    [JsonPropertyName("signature")]
    public required Ed25519Signature Signature { get; init; }

    /// <inheritdoc/>
    public MemberCertificate() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MemberCertificate(ref TLReader reader)
    {
        IssuedBy = reader.ReadSchema<IPublicKey>();
        Flags = (MemberCertificateFlag)reader.ReadInt32();
        Slot = reader.ReadInt32();
        ExpireAt = reader.ReadInt32();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            IssuedBy.GetPayloadSize(true) +
            Signature.GetPayloadSize(false) +
            12;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(IssuedBy, true);
        writer.Write((int)Flags);
        writer.Write(Slot);
        writer.Write(ExpireAt);
        writer.WriteSchema(Signature, false);
    }
    public bool VerifyIssuedPublicKey(IPublicKey publicKey)
    {
        if (IssuedBy is not PubED25519 pubEd25519)
        {
            throw new Ed25519Exception(
                $"The property '{nameof(IssuedBy)}' of a schema '{GetType().Name}' has type {IssuedBy.GetType().Name}. " +
                $"Should be assigned by '{nameof(PubED25519)}'."
            );
        }

        MemberCertificateId certificateId = new(publicKey, Flags, Slot, ExpireAt);
        bool withOpCode = true;
        Span<byte> buffer = stackalloc byte[certificateId.GetPayloadSize(withOpCode)];

        certificateId.ToBytes(buffer, withOpCode);

        return Ed25519KeyPair.VerifySign(pubEd25519.PublicPoint, buffer, Signature);
    }
    public static MemberCertificate CreateSigned(
        AdnlEd25519KeyPair keyPair,
        MemberCertificateId certificateId
    )
    {
        bool withOpCode = true;
        Span<byte> buffer = stackalloc byte[certificateId.GetPayloadSize(withOpCode)];

        certificateId.ToBytes(buffer, withOpCode);

        return new()
        {
            IssuedBy = keyPair.PublicKey,
            Flags = certificateId.Flags,
            Slot = certificateId.Slot,
            ExpireAt = certificateId.ExpireAt,
            Signature = keyPair.Sign(buffer)
        };
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new MemberCertificate(ref reader);
}