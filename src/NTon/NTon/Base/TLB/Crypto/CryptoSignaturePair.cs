using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Crypto.Ed25519;
using NTon.TLB;

namespace NTon.Base.TLB.Crypto;

/// <summary>
/// Represents a cryptographic signature TL-B schema containing the signer's identity and his signature.
/// </summary>
[TLBSchema("sig_pair$_ node_id_short:bits256 sign:CryptoSignature = CryptoSignaturePair")]
public record CryptoSignaturePair : TLBSchema, IDeserializableTLBSchema<CryptoSignaturePair>, ICryptoSignaturePair
{
    [JsonPropertyName("node_id_short")]
    public Hash NodeIdShort { get; init; } = Hash.Zero;

    [JsonPropertyName("sign")]
    public required ICryptoSignature Sign { get; init; }
    Ed25519Signature ICryptoSignaturePair.Signature => Sign switch
    {
        CryptoSignatureSimple simple => simple.Signature,
        _ => throw new NotSupportedException(Sign.GetType().Name)
    };

    /// <inheritdoc/>
    public CryptoSignaturePair() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CryptoSignaturePair(ref CellSlice slice) : base(ref slice)
    {
        NodeIdShort = new(ref slice);
        Sign = slice.Load<ICryptoSignature>();
    }
    public override int GetPayloadSize() => Hash.BitsSize + Sign.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(NodeIdShort);
        builder.StoreSchema(Sign);
    }
    public static CryptoSignaturePair Deserialize(ref CellSlice slice) => new(ref slice);
}