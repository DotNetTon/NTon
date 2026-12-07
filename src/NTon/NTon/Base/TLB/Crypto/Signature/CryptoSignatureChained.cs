using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Crypto;

[TLBSchema("chained_signature#f " +
    "signed_cert:^SignedCertificate " +
    "temp_key_signature:CryptoSignatureSimple " +
    "= CryptoSignature"
)]
public record CryptoSignatureChained : TLBSchema, ICryptoSignature
{
    internal const byte OpCode = 0xF;

    [JsonPropertyName("signed_cert")]
    public required SignedCertificate SignedCertificate { get; init; }

    [JsonPropertyName("temp_key_signature")]
    public required CryptoSignatureSimple TempKeySignature { get; init; }

    /// <inheritdoc/>
    public CryptoSignatureChained() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CryptoSignatureChained(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        SignedCertificate = slice.LoadRef<SignedCertificate>();
        TempKeySignature = new(ref slice);
    }
    public override int GetPayloadSize() => 4 + TempKeySignature.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreRefSchema(SignedCertificate);
        builder.StoreSchema(TempKeySignature);
    }
}