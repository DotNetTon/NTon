using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Crypto;
using NTon.Crypto.Ed25519;
using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode.Tests;

public abstract class SignatureSetTest<TSet, TSignature>
    where TSet : ISignatureSet
    where TSignature : ICryptoSignaturePair
{
    protected static ulong Weight => 1000000000;
    protected static ShardId ShardId { get; } = new()
    {
        Workchain = Workchain.Masterchain,
        Shard = 1L << 63
    };
    protected static uint CatchainSeqNo => 1234567890;
    protected static TonNodeBlockIdExt BlockId { get; } = new()
    {
        Workchain = ShardId.Workchain,
        Shard = ShardId.Shard,
        SeqNo = 1,
        FileHash = Hash.CreateRandom(),
        RootHash = Hash.CreateRandom()
    };
    protected static AdnlEd25519KeyPair[] ValidatorKeys { get; }
    protected static ValidatorSubset ValidatorSubset { get; }
    protected static SignatureSetValidator Validator { get; }
    static SignatureSetTest()
    {
        ushort total = 3;
        ValidatorDescriptionV2[] validators = new ValidatorDescriptionV2[total];
        ValidatorKeys = new AdnlEd25519KeyPair[total];

        for (int i = 0; i < total; i++)
        {
            AdnlEd25519KeyPair keyPair = ValidatorKeys[i] = new();
            validators[i] = new ValidatorDescriptionV2
            {
                PublicKey = new() { PubKey = keyPair.PublicKey.Key },
                Weight = Weight
            };
        }

        ValidatorSetV2 validatorSet = new(validators) { Main = (ushort)(total - 1) };
        CatchainConfigV2 catchainConfig = new();
        BlockchainConfig blockchainConfig = new BlockchainConfig
        {
            ConfigCatchain = new()
            {
                Value = catchainConfig
            },
            CurrentValidators = new()
            {
                Value = validatorSet
            }
        };

        ValidatorSubset = new(catchainConfig, validatorSet, ShardId, CatchainSeqNo);
        Validator = new(blockchainConfig, ShardId);
    }
    protected abstract TSet CreateSignatureSet(
        uint catchainSeqNo,
        uint validatorSetHash,
        IReadOnlyList<TSignature> signatures
    );
    protected abstract byte[] GetDataToSign();
    protected abstract TSignature CreateSignature(Hash nodeIdShort, Ed25519Signature signature);
    protected TSignature CreateSignature(AdnlEd25519KeyPair keyPair, byte[] dataToSign)
        => CreateSignature(keyPair.PublicKey.GetHash(), keyPair.Sign(dataToSign));
    protected abstract void AssertThrowOnDeserialize(TSet signatureSet, Hash duplicateSignatory);

    [Fact]
    public void DuplicateSignatory()
    {
        Hash signatory = Hash.CreateRandom();
        TSet signatureSet = CreateSignatureSet(
            1,
            1,
            [
                CreateSignature(
                    signatory,
                    new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
                ),
                CreateSignature(
                    Hash.CreateRandom(),
                    new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
                ),
                CreateSignature(
                    signatory,
                    new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
                )
            ]
        );

        AssertThrowOnDeserialize(signatureSet, signatory);
    }

    [Fact]
    public void WrongValidatorSetHash()
    {
        TSet signatureSet = CreateSignatureSet(CatchainSeqNo, 1, []);

        var ex = Assert.Throws<SignatureSetException>(
            () => Validator.VerifySignatures(signatureSet, BlockId)
        );
        Assert.Equal(
            $"The '{nameof(ISignatureSet.ValidatorSetHash)}' property is not equal for " +
            $"validator ({ValidatorSubset.SetHash}) and signature ({signatureSet.ValidatorSetHash}) sets.",
            ex.Message
        );
    }

    [Fact]
    public void UnknownSignatory()
    {
        TSet signatureSet = CreateSignatureSet(CatchainSeqNo, ValidatorSubset.SetHash, [
            CreateSignature(
                Hash.CreateRandom(),
                new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
            )
        ]);

        var ex = Assert.Throws<SignatureSetException>(
            () => Validator.VerifySignatures(signatureSet, BlockId)
        );
        Assert.Equal(
            $"An unknown signatory with the short ID '{signatureSet.Signatures[0].NodeIdShort.ToString(BytesEncoding.Base64)}' " +
            $"was found in the signature set.",
            ex.Message
        );
    }

    [Fact]
    public void WrongSignature()
    {
        Hash signatory = ValidatorKeys[0].PublicKey.GetHash();
        TSet signatureSet = CreateSignatureSet(CatchainSeqNo, ValidatorSubset.SetHash, [
            CreateSignature(signatory, new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize)))
        ]);

        var ex = Assert.Throws<SignatureSetException>(
            () => Validator.VerifySignatures(signatureSet, BlockId)
        );
        Assert.Equal(
            $"The validator signature with the short ID '{signatory.ToString(BytesEncoding.Base64)}' is invalid.",
            ex.Message
        );
    }

    [Fact]
    public void TooSmallWeight()
    {
        TSet signatureSet = CreateSignatureSet(CatchainSeqNo, ValidatorSubset.SetHash, [
            CreateSignature(ValidatorKeys[0], GetDataToSign())
        ]);

        var ex = Assert.Throws<SignatureSetException>(
            () => Validator.VerifySignatures(signatureSet, BlockId)
        );
        Assert.Equal(
            "The total weight of signatures is too small. " +
            $"The total weight of signatures is {Weight}. " +
            $"The total weight of validators is {ValidatorSubset.TotalWeight}.",
            ex.Message
        );
    }

    [Fact]
    public void TotalWeight()
    {
        TSet signatureSet = CreateSignatureSet(CatchainSeqNo, ValidatorSubset.SetHash, [
            CreateSignature(ValidatorKeys[0], GetDataToSign()),
            CreateSignature(ValidatorKeys[1], GetDataToSign())
        ]);

        Assert.Equal(
            2 * Weight,
            Validator.VerifySignatures(signatureSet, BlockId)
        );
    }
}