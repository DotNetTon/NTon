using System.Text.Json.Serialization;
using NTon.Crypto.Ed25519;
using NTon.TLB;

namespace NTon.Base.TLB.Crypto;

[TLBSchema("_ CryptoSignatureSimple = CryptoSignature")]
[TLBSchema("ed25519_signature#5 R:bits256 s:bits256 = CryptoSignatureSimple")]
public record CryptoSignatureSimple : TLBSchema, ICryptoSignature, IDeserializableTLBSchema<CryptoSignatureSimple>
{
    internal const byte OpCode = 0x5;

    [JsonPropertyName(nameof(R))]
    public Hash R { get; private init; } = Hash.Zero;

    [JsonPropertyName("s")]
    public Hash S { get; private init; } = Hash.Zero;

    [JsonIgnore]
    public Ed25519Signature Signature
    {
        get;
        init
        {
            field = value;
            R = new(value.Bytes[..Hash.BytesSize]);
            R = new(value.Bytes[Hash.BytesSize..]);
        }
    } = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public CryptoSignatureSimple() { }

    /// <inheritdoc/>
    public CryptoSignatureSimple(ref CellSlice slice) : base(ref slice) => Signature = new(ref slice);
    public override int GetPayloadSize() => 516;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreSchema(Signature);
    }
    public static CryptoSignatureSimple Deserialize(ref CellSlice slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        return new(ref slice);
    }
}