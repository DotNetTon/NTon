using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;

namespace NTon.TonNode.Tests;

public class ValidatorSetRandomTest
{
    private static readonly ShardId ShardId = new()
    {
        Workchain = Workchain.Masterchain,
        Shard = 1L << 63
    };
    private const uint CatchainSeqNo = 1234567890;

    [Fact]
    public void WithoutSeed()
    {
        Span<byte> buffer = stackalloc byte[ValidatorSetRandom.BufferSize];
        ValidatorSetRandom random = new(buffer, ShardId, CatchainSeqNo);

        Assert.Equal(18415013999421153230, random.NextUlong());
        Assert.Equal(10958785214449797110, random.NextRanged(ulong.MaxValue));
    }

    [Fact]
    public void WithSeed()
    {
        Span<byte> buffer = stackalloc byte[ValidatorSetRandom.BufferSize];
        ValidatorSetRandom random = new(buffer, ShardId, CatchainSeqNo, Hash.MaxValue);

        Assert.Equal(8287352621570553744UL, random.NextUlong());
        Assert.Equal(6465827089472100223UL, random.NextRanged(ulong.MaxValue));
    }

    [Fact]
    public void Increment()
    {
        Span<byte> buffer = stackalloc byte[ValidatorSetRandom.BufferSize];
        ValidatorSetRandom random = new(buffer, ShardId, CatchainSeqNo);
        ulong[] expectedValues = [
            18415013999421153230UL,
            10958785214449797111UL,
            12232318385521030058UL,
            7845500845385701981UL,
            4934939406703541061UL,
            8823851395610484973UL,
            3328937425104453003UL,
            5822957290637328837UL,
            13721173457263373538UL,
            4840231194439534437UL
        ];

        Assert.Equal(10, expectedValues.Length);

        foreach (ulong value in expectedValues)
            Assert.Equal(value, random.NextUlong());
    }
}