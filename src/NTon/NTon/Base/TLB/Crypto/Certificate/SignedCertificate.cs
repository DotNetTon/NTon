using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Crypto;

[TLBSchema("signed_certificate$_ " +
    "certificate:Certificate " +
    "certificate_signature:CryptoSignature " +
    "= SignedCertificate"
)]
public record SignedCertificate : TLBSchema, IDeserializableTLBSchema<SignedCertificate>
{
    [JsonPropertyName("certificate")]
    public required Certificate Certificate { get; init; }

    [JsonPropertyName("certificate_signature")]
    public required ICryptoSignature CertificateSignature { get; init; }

    /// <inheritdoc/>
    public SignedCertificate() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SignedCertificate(ref CellSlice slice) : base(ref slice)
    {
        Certificate = new(ref slice);
        CertificateSignature = slice.Load<ICryptoSignature>();
    }
    public override int GetPayloadSize() => Certificate.GetPayloadSize() + CertificateSignature.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Certificate);
        builder.StoreSchema(CertificateSignature);
    }
    public static SignedCertificate Deserialize(ref CellSlice slice) => new(ref slice);
}