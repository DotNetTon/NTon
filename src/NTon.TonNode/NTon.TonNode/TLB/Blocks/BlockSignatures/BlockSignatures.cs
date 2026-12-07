using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Crypto;
using NTon.TLB;
using NTon.TLB.Json;
using NTon.TonNode.SignatureSet;
using UInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.TonNode.TLB.Blocks;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(BlockSignaturesOrdinary), "block_signatures_ordinary")]
[JsonDerivedType(typeof(BlockSignaturesSimplex), "block_signatures_simplex")]
public abstract record BlockSignatures : TLBSchema, IDeserializableTLBSchema<BlockSignatures>, ISignatureSet
{
    [JsonPropertyName("validator_list_hash_short")]
    public uint ValidatorSetHash { get; init; }

    [JsonPropertyName("catchain_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("sig_count")]
    public int SignaturesCount { get; }

    [JsonPropertyName("sig_weight")]
    public ulong SignaturesWeight { get; init; }

    [JsonPropertyName("signatures")]
    public IReadOnlyList<CryptoSignaturePair> Signatures { get; }
    IReadOnlyList<ICryptoSignaturePair> ISignatureSet.Signatures => Signatures;
    private readonly BlockSignaturesList _signatures;

    /// <inheritdoc/>
    internal BlockSignatures(IReadOnlyList<CryptoSignaturePair> signatures)
    {
        Signatures = signatures;
        SignaturesCount = signatures.Count;
        _signatures = new(SignaturesCount);

        for (int i = 0; i < signatures.Count; i++)
            _signatures.Add((UInt16)i, signatures[i]);
    }

    /// <inheritdoc/>
    internal BlockSignatures(ref CellSlice slice) : base(ref slice)
    {
        ValidatorSetHash = slice.LoadUInt32();
        CatchainSeqNo = slice.LoadUInt32();
        SignaturesCount = slice.LoadInt32();
        SignaturesWeight = slice.LoadUInt64();
        _signatures = new(ref slice);

        if (SignaturesCount != _signatures.Count)
        {
            throw new CellSliceException(
                $"The number of signatures in the list " +
                $"is not equal to the value of the '{nameof(SignaturesCount)}' property.",
                ref slice
            );
        }

        List<CryptoSignaturePair> signatures = new(SignaturesCount);

        foreach (CryptoSignaturePair signature in _signatures.Values)
        {
            for (int q = signatures.Count - 1; q >= 0; q--)
            {
                if (signature.NodeIdShort.Equals(signatures[q].NodeIdShort))
                {
                    throw new CellSliceException(
                        $"Found duplicate '{signature.NodeIdShort}' in unique list.",
                        ref slice
                    );
                }
            }

            signatures.Add(signature);
        }

        Signatures = signatures.AsReadOnly();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(ValidatorSetHash);
        builder.StoreUInt32(CatchainSeqNo);
        builder.StoreInt32(SignaturesCount);
        builder.StoreUInt64(SignaturesWeight);
        builder.StoreSchema(_signatures);
    }
    public static BlockSignatures Deserialize(ref CellSlice slice)
    {
        byte schema = slice.LoadUInt8();

        return schema switch
        {
            BlockSignaturesOrdinary.OpCode => new BlockSignaturesOrdinary(ref slice),
            BlockSignaturesSimplex.OpCode => new BlockSignaturesSimplex(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    BlockSignaturesOrdinary.OpCode,
                    BlockSignaturesSimplex.OpCode
                ],
                schema,
                ref slice
            )
        };
    }
}