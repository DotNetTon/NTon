using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Crypto;

[TLBSchema(0xA419B7D, "certificate_env#a419b7d certificate:Certificate = CertificateEnv")]
public record CertificateEnv : OpCodeTLBSchema<CertificateEnv>, IDeserializableTLBSchema<CertificateEnv>
{
    [JsonPropertyName("certificate")]
    public required Certificate Certificate { get; init; }

    /// <inheritdoc/>
    public CertificateEnv() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CertificateEnv(ref CellSlice slice) => Certificate = new(ref slice);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(OpCode);
        builder.StoreSchema(Certificate);
    }
    public static CertificateEnv Deserialize(ref CellSlice slice) => new(ref slice);
}