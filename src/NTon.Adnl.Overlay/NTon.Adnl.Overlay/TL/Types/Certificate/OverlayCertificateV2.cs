using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.Crypto;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.certificateV2 " +
    "issued_by:PublicKey " +
    "expire_at:int " +
    "max_size:int " +
    "flags:int " +
    "signature:bytes " +
    "= overlay.Certificate"
)]
public record OverlayCertificateV2 : TLSchema<OverlayCertificateV2>, IVerifiableOverlayCertificate
{
    [JsonPropertyName("issued_by")]
    public required IPublicKey IssuedBy { get; init; }

    [JsonPropertyName("expire_at")]
    public int ExpireAt { get; init; }

    [JsonPropertyName("max_size")]
    public int MaxSize { get; init; }

    [JsonPropertyName("flags")]
    public OverlayCertificateFlag Flags { get; init; }

    [JsonPropertyName("signature")]
    public required Ed25519Signature Signature { get; init; }

    /// <inheritdoc/>
    public OverlayCertificateV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OverlayCertificateV2(ref TLReader reader)
    {
        IssuedBy = reader.ReadSchema<IPublicKey>();
        ExpireAt = reader.ReadInt32();
        MaxSize = reader.ReadInt32();
        Flags = (OverlayCertificateFlag)reader.ReadInt32();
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
        writer.Write(ExpireAt);
        writer.Write(MaxSize);
        writer.Write((int)Flags);
        writer.WriteSchema(Signature, false);
    }
    public bool VerifyIssuedPublicKey(PubOverlay overlayId, IPublicKey publicKey)
    {
        if (IssuedBy is not PubED25519 pubEd25519)
        {
            throw new Ed25519Exception(
                $"The property '{nameof(IssuedBy)}' of a schema '{GetType().Name}' has type {IssuedBy.GetType().Name}. " +
                $"Should be assigned by '{nameof(PubED25519)}'."
            );
        }

        OverlayCertificateIdV2 certificateId = new(overlayId, publicKey, ExpireAt, MaxSize, Flags);
        bool withOpCode = true;
        Span<byte> buffer = stackalloc byte[certificateId.GetPayloadSize(withOpCode)];

        certificateId.ToBytes(buffer, withOpCode);

        return Ed25519KeyPair.VerifySign(pubEd25519.PublicPoint, buffer, Signature);
    }
    public static OverlayCertificateV2 CreateSigned(
        AdnlEd25519KeyPair keyPair,
        OverlayCertificateIdV2 certificateId
    )
    {
        bool withOpCode = true;
        Span<byte> buffer = stackalloc byte[certificateId.GetPayloadSize(withOpCode)];

        certificateId.ToBytes(buffer, withOpCode);

        return new()
        {
            IssuedBy = keyPair.PublicKey,
            ExpireAt = certificateId.ExpireAt,
            MaxSize = certificateId.MaxSize,
            Flags = certificateId.Flags,
            Signature = keyPair.Sign(buffer)
        };
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayCertificateV2(ref reader);
}