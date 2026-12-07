using NTon.Base.TLB.Crypto;
using NTon.TonNode.Consensus.TL;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.Tests;

public abstract class SignatureSetSimplexTest<TSet, TSignature> : SignatureSetTest<TSet, TSignature>
    where TSet : ISignatureSetSimplex
    where TSignature : ICryptoSignaturePair
{
    protected const int Slot = 123;
    protected static readonly Hash SessionId = Hash.CreateRandom();
    protected static readonly CandidateHashDataEmpty Candidate = new()
    {
        Block = BlockId,
        Parent = new()
    };
    private static readonly byte[] DataToSign;
    static SignatureSetSimplexTest()
    {
        CandidateId candidateId = new()
        {
            Slot = Slot,
            Hash = Candidate.GetHash()
        };
        FinalizeVote unsignedVote = new() { Id = candidateId };
        DataToSign dataToSign = new()
        {
            SessionId = SessionId,
            Data = new(unsignedVote.ToBytes(true))
        };

        DataToSign = dataToSign.ToBytes(true);
    }
    protected override byte[] GetDataToSign() => DataToSign;
    protected abstract TSet CreateSignatureSet(
        IReadOnlyList<TSignature> signatures,
        bool final,
        ICandidateHashData candidate
    );

    [Fact]
    public void WrongBlockId()
    {
        TSet signatureSet = CreateSignatureSet([], true, new CandidateHashDataEmpty
        {
            Block = new(),
            Parent = new()
        });

        Assert.NotEqual(BlockId, signatureSet.Candidate.Block);
        var ex = Assert.Throws<SignatureSetException>(
            () => Validator.VerifySignatures(signatureSet, BlockId)
        );
        Assert.Equal("Candidate block ID mismatch.", ex.Message);
    }
}