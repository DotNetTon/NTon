using NTon.Crypto.Ed25519;
using NTon.TonNode.TL;
using Org.BouncyCastle.Math.EC.Rfc8032;

namespace NTon.TonNode.SignatureSet;

public interface ISignatureSetValidator
{
    /// <summary>
    /// Verifies signature set for block.
    /// </summary>
    /// <param name="signatureSet">The signature set to verify.</param>
    /// <param name="blockIdExt">The block ID.</param>
    /// <returns>The total weight of signatures.</returns>
    /// <exception cref="SignatureSetException"/>
    /// <inheritdoc cref="Ed25519KeyPair.VerifySign(Ed25519.PublicPoint, ReadOnlySpan{byte}, Ed25519Signature)" path="/exception"/>
    ulong VerifySignatures(ISignatureSet signatureSet, IBlockIdExt blockIdExt);
}