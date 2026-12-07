using NTon.Base.TLB.Config;
using NTon.Base.TLB.Crypto;
using NTon.Crypto.Ed25519;
using NTon.TL;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode.SignatureSet;

public class SignatureSetValidator(IBlockchainConfig blockchainConfig, ShardId shardId) : ISignatureSetValidator
{
    public ulong VerifySignatures(ISignatureSet signatureSet, IBlockIdExt blockIdExt)
    {
        ValidatorSubset validatorSubset = new(
            blockchainConfig.ConfigCatchain.Value,
            blockchainConfig.CurrentValidators.Value,
            shardId,
            signatureSet.CatchainSeqNo
        );

        if (signatureSet.ValidatorSetHash != validatorSubset.SetHash)
        {
            throw new SignatureSetException(
                $"The '{nameof(ISignatureSet.ValidatorSetHash)}' property is not equal for " +
                $"validator ({validatorSubset.SetHash}) and signature ({signatureSet.ValidatorSetHash}) sets."
            );
        }

        ulong weight = 0;
        Span<byte> data = stackalloc byte[signatureSet.DataToSignSize];
        TLWriter writer = new(data);

        signatureSet.SerializeDataToSign(blockIdExt, ref writer);
        writer.EndWrite();

        for (int i = 0, count = signatureSet.Signatures.Count; i < count; i++)
        {
            ICryptoSignaturePair signaturePair = signatureSet.Signatures[i];
            Hash validatorId = signaturePair.NodeIdShort;

            if (!validatorSubset.TryGetValidator(validatorId, out ValidatorDescription? validator))
            {
                throw new SignatureSetException(
                    $"An unknown signatory with the short ID '{validatorId.ToString(BytesEncoding.Base64)}' " +
                    $"was found in the signature set."
                );
            }

            if (!Ed25519KeyPair.VerifySign(validator.PublicKey.Ed25519Key.PublicPoint, data, signaturePair.Signature))
            {
                throw new SignatureSetException(
                    $"The validator signature with the short ID '{validatorId.ToString(BytesEncoding.Base64)}' is invalid."
                );
            }

            weight += validator.Weight;
        }

        if (weight * 3 <= validatorSubset.TotalWeight * 2)
        {
            throw new SignatureSetException(
         "The total weight of signatures is too small. " +
                $"The total weight of signatures is {weight}. " +
                $"The total weight of validators is {validatorSubset.TotalWeight}."
            );
        }

        return weight;
    }
}