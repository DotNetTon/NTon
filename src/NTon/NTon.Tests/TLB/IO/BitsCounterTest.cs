using NTon.TLB;
using NTon.Utils;

namespace NTon.Tests.CellsTest.IO;

public class BitsCounterTest
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(10)]
    public void FromBytes(int bytesCount)
    {
        BitsCounter bitsCounter = BitsCounter.FromBytes(bytesCount);

        Assert.Equal(bytesCount, bitsCounter.BytesLength);
        Assert.Equal(bytesCount * BitsHelper.BitsInByte, bitsCounter.BitsLength);
        Assert.Equal(0, bitsCounter.BitIndex);
        Assert.Equal(0, bitsCounter.ByteIndex);
        Assert.Equal(bitsCounter.BytesLength, bitsCounter.BytesAvailable);
        Assert.Equal(0, bitsCounter.BitsUsed);
        Assert.False(bitsCounter.BitsAreShifted);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    [InlineData(10)]
    public void FromBits(int bitsCount)
    {
        BitsCounter bitsCounter = BitsCounter.FromBits(bitsCount);

        Assert.Equal(bitsCount / BitsHelper.BitsInByte, bitsCounter.BytesLength);
        Assert.Equal(bitsCount, bitsCounter.BitsLength);
        Assert.Equal(0, bitsCounter.BitIndex);
        Assert.Equal(0, bitsCounter.ByteIndex);
        Assert.Equal(bitsCounter.BytesLength, bitsCounter.BytesAvailable);
        Assert.Equal(0, bitsCounter.BitsUsed);
        Assert.False(bitsCounter.BitsAreShifted);
    }

    [Fact]
    public void IncrementByOneBit()
    {
        int bitsCount = 16;
        BitsCounter bitsCounter = BitsCounter.FromBits(bitsCount);

        for (int i = 0; i < bitsCount; i++)
        {
            Assert.Equal(i / BitsHelper.BitsInByte, bitsCounter.ByteIndex);
            Assert.Equal(i % BitsHelper.BitsInByte, bitsCounter.BitIndex);
            Assert.Equal(bitsCount--, bitsCounter.BitsAvailable);
            bitsCounter.IncrBit();
        }
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(0, 8)]
    [InlineData(0, 10)]
    [InlineData(1, 5)]
    [InlineData(1, 8)]
    [InlineData(1, 10)]
    [InlineData(5, 6)]
    public void Increment(int startOffset, int incrementCount)
    {
        int bitsCount = BitsHelper.BitsInShort;
        int bitsUsed = startOffset + incrementCount;
        BitsCounter bitsCounter = BitsCounter.FromBits(bitsCount);

        if (startOffset > 0)
            bitsCounter.IncrBit(startOffset);

        bitsCounter.IncrBit(incrementCount);

        Assert.Equal(bitsUsed % BitsHelper.BitsInByte, bitsCounter.BitIndex);
        Assert.Equal(bitsUsed / BitsHelper.BitsInByte, bitsCounter.ByteIndex);
        Assert.Equal(bitsUsed, bitsCounter.BitsUsed);
        Assert.Equal(bitsUsed % BitsHelper.BitsInByte != 0, bitsCounter.BitsAreShifted);
    }

    [Fact]
    public void Clone()
    {
        BitsCounter bitsCounter = BitsCounter.FromBits(128);
        bitsCounter.IncrBit(35);

        BitsCounter clone1 = bitsCounter.Clone(bitsCounter.BitsLength);
        AssertClone(bitsCounter, clone1);
        Assert.Equal(bitsCounter.BitsLength / BitsHelper.BitsInByte, clone1.BytesLength);
        Assert.Equal(bitsCounter.BitsLength, clone1.BitsLength);

        int bitsCount = 100;
        BitsCounter clone2 = bitsCounter.Clone(bitsCount);
        AssertClone(bitsCounter, clone2);
        Assert.Equal(bitsCount / BitsHelper.BitsInByte, clone2.BytesLength);
        Assert.Equal(bitsCount, clone2.BitsLength);
    }

    private static void AssertClone(BitsCounter bitsCounter1, BitsCounter bitsCounter2)
    {
        Assert.Equal(bitsCounter1.BitIndex, bitsCounter2.BitIndex);
        Assert.Equal(bitsCounter1.BitNumber, bitsCounter2.BitNumber);
        Assert.Equal(bitsCounter1.ByteIndex, bitsCounter2.ByteIndex);
        Assert.Equal(bitsCounter1.BitsUsed, bitsCounter2.BitsUsed);
        Assert.Equal(bitsCounter1.BitsAreShifted, bitsCounter2.BitsAreShifted);
    }
}