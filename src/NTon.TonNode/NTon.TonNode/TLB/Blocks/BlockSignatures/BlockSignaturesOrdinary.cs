using NTon.Base.TLB.Crypto;
using NTon.TLB;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.TLB.Blocks;

[TLBSchema("block_signatures_ordinary#11 " +
    "validator_list_hash_short:uint32 " +
    "catchain_seqno:uint32 " +
    "sig_count:uint32 " +
    "sig_weight:uint64 " +
    "signatures:(HashmapE 16 CryptoSignaturePair) " +
    "= BlockSignatures"
)]
public record BlockSignaturesOrdinary : BlockSignatures, ISignatureSetOrdinary
{
    public const byte OpCode = 0x11;

    /// <inheritdoc/>
    public BlockSignaturesOrdinary(IReadOnlyList<CryptoSignaturePair> signatures) : base(signatures) { }

    /// <inheritdoc/>
    internal BlockSignaturesOrdinary(ref CellSlice slice) : base(ref slice) { }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
    }
}