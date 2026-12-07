using NTon.Base.TLB.Crypto;
using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests;

public abstract class SignatureSetOrdinaryTest<TSet, TSignature> : SignatureSetTest<TSet, TSignature>
    where TSet : ISignatureSetOrdinary
    where TSignature : ICryptoSignaturePair
{
    private static readonly byte[] DataToSign;
    static SignatureSetOrdinaryTest()
    {
        TonBlockId tonBlockId = new()
        {
            FileHash = BlockId.FileHash,
            RootCellHash = BlockId.RootHash
        };

        DataToSign = tonBlockId.ToBytes(true);
    }
    protected override byte[] GetDataToSign() => DataToSign;
}