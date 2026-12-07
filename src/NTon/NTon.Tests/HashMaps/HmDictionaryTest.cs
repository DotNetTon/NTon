using NTon.Base.TLB.HashMaps;

namespace NTon.Tests.HashMaps;

public class HmDictionaryTest
{
    [Fact]
    public void Resize()
    {
        HmDictionary<int> origin = new();

        Assert.Equal(0, origin.Count);
        Assert.Equal(0, origin.Capacity);

        origin.Add(KeySlice.Empty, 0);

        Assert.Equal(1, origin.Count);
        Assert.Equal(4, origin.Capacity);

        origin.Add(new KeySlice(new byte[] { 0b01000000 }, 8), 64);
        origin.Add(new KeySlice(new byte[] { 0b10000000 }, 8), 128);
        origin.Add(new KeySlice(new byte[] { 0b00000001 }, 8), 1);
        origin.Add(new KeySlice(new byte[] { 0b00000010 }, 8), 2);

        Assert.Equal(5, origin.Count);
        Assert.Equal(8, origin.Capacity);
    }

    [Fact]
    public void Slice()
    {
        HmDictionary<int> dict = new(3);
        dict.Add(new KeySlice(new byte[] { 0b00000000 }, 8), 0);
        dict.Add(new KeySlice(new byte[] { 0b01000000 }, 8), 64);
        dict.Add(new KeySlice(new byte[] { 0b10000000 }, 8), 128);

        HmDictionarySlice<int> origin = new(dict);
        origin.SliceByKeyBit(out HmDictionarySlice<int> left, out HmDictionarySlice<int> right);

        Assert.Equal(2, left.Count);
        Assert.Equal(1, right.Count);
        Assert.Equal(origin[0], left[0]);
        Assert.Equal(origin[1], left[1]);
        Assert.Equal(origin[2], right[0]);
        AssertSlicePos(origin, 1);

        left.SliceByKeyBit(out HmDictionarySlice<int> leftLeft, out HmDictionarySlice<int> leftRight);
        right.SliceByKeyBit(out HmDictionarySlice<int> rightLeft, out HmDictionarySlice<int> rightRight);

        Assert.Equal(1, leftLeft.Count);
        Assert.Equal(1, leftRight.Count);
        Assert.Equal(0, rightLeft.Count);
        Assert.Equal(1, rightRight.Count);
        Assert.Equal(origin[0], leftLeft[0]);
        Assert.Equal(origin[1], leftRight[0]);
        Assert.Equal(origin[2], rightRight[0]);
        AssertSlicePos(origin, 2);

        leftRight.SliceByKeyBit(out _, out _);
    }
    private static void AssertSlicePos(HmDictionarySlice<int> dict, int pos)
    {
        foreach (KeySlice keySlice in dict.Keys)
            Assert.Equal(pos, keySlice.BitsUsed);
    }
}