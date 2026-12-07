using System.Buffers.Binary;
using NTon.Base.TLB.Config;
using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests;

public class ValidatorSubsetTest
{
    private const ulong Weight = 1000000000;
    private const uint CatchainSeqNo = 1234567890;
    private static readonly CatchainConfigV2 CatchainConfig = new()
    {
        ShuffleMcValidators = true,
        ShardValidatorsNum = 23
    };
    private static readonly ShardId ShardId = new()
    {
        Workchain = Workchain.Masterchain,
        Shard = 1L << 63
    };
    private static readonly ValidatorSetV2 ValidatorSet;
    static ValidatorSubsetTest()
    {
        ushort total = 300;
        ValidatorDescriptionV2[] validators = new ValidatorDescriptionV2[total];

        for (int i = 0; i < total; i++)
        {
            byte[] key = new byte[32];

            for (int q = 0; q < key.Length; q += 2)
                BinaryPrimitives.WriteInt32LittleEndian(key, i);

            validators[i] = new ValidatorDescriptionV2
            {
                PublicKey = new() { PubKey = new(key, false) },
                Weight = Weight
            };
        }

        ValidatorSet = new(validators) { Main = 100 };
    }

    [Fact]
    public void MasterchainShuffle()
    {
        ValidatorSubset subset = new(CatchainConfig, ValidatorSet, ShardId, CatchainSeqNo);

        Assert.Equal(CatchainSeqNo, subset.CatchainSeqNo);
        Assert.Equal(100, subset.Count);
        Assert.Equal(595259593U, subset.SetHash);
        Assert.Equal(100 * Weight, subset.TotalWeight);
        AssertUnique(subset);

        Assert.True(subset.TryGetValidator(
            ValidatorSet.List[69].PublicKey.Ed25519Key.GetHash(),
            out ValidatorDescription? validator
        ));
        Assert.Equal(validator, subset.First());

        Assert.True(subset.TryGetValidator(
            ValidatorSet.List[50].PublicKey.Ed25519Key.GetHash(),
            out validator
        ));
        Assert.Equal(validator, subset.Last());
    }

    [Fact]
    public void MasterchainHead()
    {
        ValidatorSubset subset = new(
            CatchainConfig with { ShuffleMcValidators = false },
            ValidatorSet,
            ShardId,
            CatchainSeqNo
        );

        Assert.Equal(CatchainSeqNo, subset.CatchainSeqNo);
        Assert.Equal(100, subset.Count);
        Assert.Equal(3271465962U, subset.SetHash);
        Assert.Equal(100 * Weight, subset.TotalWeight);
        AssertUnique(subset);

        Assert.True(subset.TryGetValidator(
            ValidatorSet.List[0].PublicKey.Ed25519Key.GetHash(),
            out ValidatorDescription? validator
        ));
        Assert.Equal(validator, subset.First());

        Assert.True(subset.TryGetValidator(
            ValidatorSet.List[99].PublicKey.Ed25519Key.GetHash(),
            out validator
        ));
        Assert.Equal(validator, subset.Last());
    }

    [Fact]
    public void ShardchainShuffle()
    {
        ValidatorSubset subset = new(
            CatchainConfig,
            ValidatorSet,
            ShardId with { Workchain = 0 },
            CatchainSeqNo
        );

        Assert.Equal(CatchainSeqNo, subset.CatchainSeqNo);
        Assert.Equal(CatchainConfig.ShardValidatorsNum, subset.Count);
        Assert.Equal(412283994U, subset.SetHash);
        Assert.Equal((ulong)subset.Count, subset.TotalWeight);
        AssertUnique(subset);

        Assert.True(subset.TryGetValidator(
            ValidatorSet.List[23].PublicKey.Ed25519Key.GetHash(),
            out ValidatorDescription? validator
        ));
        Assert.Equal(validator, subset.First());

        Assert.True(subset.TryGetValidator(
            ValidatorSet.List[190].PublicKey.Ed25519Key.GetHash(),
            out validator
        ));
        Assert.Equal(validator, subset.Last());
    }
    private static void AssertUnique(ValidatorSubset subset)
    {
        HashSet<Hash> uniqueList = [];

        foreach (ValidatorDescription validator in subset)
            Assert.True(uniqueList.Add(validator.PublicKey.PubKey));
    }
}