using NTon.Base.TLB.Crypto;
using NTon.Crypto.Ed25519;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.Tests.TLBSchemas;

public class BlockSignaturesOrdinaryTest : SignatureSetOrdinaryTest<BlockSignaturesOrdinary, CryptoSignaturePair>
{
    protected override BlockSignaturesOrdinary CreateSignatureSet(
        uint catchainSeqNo,
        uint validatorSetHash,
        IReadOnlyList<CryptoSignaturePair> signatures
    )
    {
        return new(signatures)
        {
            CatchainSeqNo = catchainSeqNo,
            ValidatorSetHash = validatorSetHash
        };
    }
    protected override CryptoSignaturePair CreateSignature(Hash nodeIdShort, Ed25519Signature signature)
        => new() { NodeIdShort = nodeIdShort, Sign = new CryptoSignatureSimple { Signature = signature } };
    protected override void AssertThrowOnDeserialize(BlockSignaturesOrdinary signatureSet, Hash duplicateSignatory)
    {
        Cell data = signatureSet.ToCell();
        var ex = Assert.Throws<CellSliceException>(() => data.Load<BlockSignatures>());
        Assert.Equal($"Found duplicate '{duplicateSignatory}' in unique list.", ex.Message);
    }
}