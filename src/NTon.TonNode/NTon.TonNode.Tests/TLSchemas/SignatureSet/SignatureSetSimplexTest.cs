using NTon.Crypto.Ed25519;
using NTon.TL;
using NTon.TonNode.Consensus.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.TLSchemas;

public class SignatureSetSimplexTest : SignatureSetSimplexTest<SignatureSetSimplex, BlockSignature>
{
    protected override SignatureSetSimplex CreateSignatureSet(
        uint catchainSeqNo,
        uint validatorSetHash,
        IReadOnlyList<BlockSignature> signatures
    )
    {
        return new()
        {
            Final = true,
            CatchainSeqNo = catchainSeqNo,
            ValidatorSetHash = validatorSetHash,
            Signatures = signatures,
            SessionId = SessionId,
            Slot = Slot,
            Candidate = Candidate
        };
    }
    protected override SignatureSetSimplex CreateSignatureSet(
        IReadOnlyList<BlockSignature> signatures,
        bool final,
        ICandidateHashData candidate
    )
    {
        return new()
        {
            Final = final,
            CatchainSeqNo = CatchainSeqNo,
            ValidatorSetHash = ValidatorSubset.SetHash,
            Signatures = signatures,
            SessionId = SessionId,
            Slot = Slot,
            Candidate = candidate
        };
    }
    protected override BlockSignature CreateSignature(Hash nodeIdShort, Ed25519Signature signature)
        => new() { Who = nodeIdShort, Signature = signature };
    protected override void AssertThrowOnDeserialize(SignatureSetSimplex signatureSet, Hash duplicateSignatory)
    {
        byte[] data = signatureSet.ToBytes(true);
        var ex = Assert.Throws<TLReaderException>(() => TLSchemaMap.DeserializeSchema<SignatureSetSimplex>(data));
        Assert.Equal($"Found duplicate '{duplicateSignatory}' in unique list.", ex.Message);
    }

    [Fact]
    public void CandidateHashOnDeserialize()
    {
        byte[] data = CreateSignatureSet(1, 1, []).ToBytes(true);
        SignatureSetSimplex signatureSet = TLSchemaMap.DeserializeSchema<SignatureSetSimplex>(data);

        Assert.Equal(signatureSet.Candidate.GetHash(), signatureSet.GetCandidateHash());
    }

    [Fact]
    public void NotFinal()
    {
        CandidateId candidateId = new()
        {
            Slot = Slot,
            Hash = Candidate.GetHash()
        };
        NotarizeVote unsignedVote = new() { Id = candidateId };
        DataToSign dataToSign = new()
        {
            SessionId = SessionId,
            Data = new(unsignedVote.ToBytes(true))
        };
        byte[] data = dataToSign.ToBytes(true);
        SignatureSetSimplex signatureSet = CreateSignatureSet([
            CreateSignature(ValidatorKeys[0], data),
            CreateSignature(ValidatorKeys[1], data)
        ], false, Candidate);

        Assert.Equal(
            2 * Weight,
            Validator.VerifySignatures(signatureSet, BlockId)
        );
    }
}