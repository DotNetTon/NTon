using NTon.Base.TLB.Crypto;
using NTon.Crypto.Ed25519;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TonNode.Consensus.TL;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.Tests.TLBSchemas;

public class BlockSignaturesSimplexTest : SignatureSetSimplexTest<BlockSignaturesSimplex, CryptoSignaturePair>
{
    protected override BlockSignaturesSimplex CreateSignatureSet(
        uint catchainSeqNo,
        uint validatorSetHash,
        IReadOnlyList<CryptoSignaturePair> signatures
    )
    {
        return new(signatures)
        {
            CatchainSeqNo = catchainSeqNo,
            ValidatorSetHash = validatorSetHash,
            SessionId = SessionId,
            Slot = Slot,
            Candidate = Candidate
        };
    }
    protected override BlockSignaturesSimplex CreateSignatureSet(
        IReadOnlyList<CryptoSignaturePair> signatures,
        bool final,
        ICandidateHashData candidate
    )
    {
        return new(signatures)
        {
            CatchainSeqNo = CatchainSeqNo,
            ValidatorSetHash = ValidatorSubset.SetHash,
            SessionId = SessionId,
            Slot = Slot,
            Candidate = candidate
        };
    }
    protected override CryptoSignaturePair CreateSignature(Hash nodeIdShort, Ed25519Signature signature)
        => new() { NodeIdShort = nodeIdShort, Sign = new CryptoSignatureSimple { Signature = signature } };
    protected override void AssertThrowOnDeserialize(BlockSignaturesSimplex signatureSet, Hash duplicateSignatory)
    {
        Cell data = signatureSet.ToCell();
        var ex = Assert.Throws<CellSliceException>(() => data.Load<BlockSignatures>());
        Assert.Equal($"Found duplicate '{duplicateSignatory}' in unique list.", ex.Message);
    }

    [Fact]
    public void CandidateHashOnDeserialize()
    {
        Cell data = CreateSignatureSet(1, 1, []).ToCell();
        BlockSignaturesSimplex signatureSet = (BlockSignaturesSimplex)data.Load<BlockSignatures>();

        Assert.Equal(signatureSet.Candidate.GetHash(), signatureSet.GetCandidateHash());
    }
}