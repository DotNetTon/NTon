using NTon.Crypto.Ed25519;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.TLSchemas;

public class SignatureSetOrdinaryTest : SignatureSetOrdinaryTest<SignatureSetOrdinary, BlockSignature>
{
    protected override SignatureSetOrdinary CreateSignatureSet(
        uint catchainSeqNo,
        uint validatorSetHash,
        IReadOnlyList<BlockSignature> signatures
    )
    {
        return new()
        {
            CatchainSeqNo = catchainSeqNo,
            ValidatorSetHash = validatorSetHash,
            Signatures = signatures
        };
    }
    protected override BlockSignature CreateSignature(Hash nodeIdShort, Ed25519Signature signature)
        => new() { Who = nodeIdShort, Signature = signature };
    protected override void AssertThrowOnDeserialize(SignatureSetOrdinary signatureSet, Hash duplicateSignatory)
    {
        byte[] data = signatureSet.ToBytes(true);
        var ex = Assert.Throws<TLReaderException>(() => TLSchemaMap.DeserializeSchema<SignatureSetOrdinary>(data));
        Assert.Equal($"Found duplicate '{duplicateSignatory}' in unique list.", ex.Message);
    }
}