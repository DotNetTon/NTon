using NTon.TLB.Cells;

namespace NTon.Tests.CellsTest;

public class LevelMaskTest
{
    [Theory]
    [InlineData(LevelMask.Min - 1)]
    [InlineData(LevelMask.Max + 1)]
    public void Constraints(int mask)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LevelMask(mask));
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 1)]
    [InlineData(2, 2, 1)]
    [InlineData(3, 2, 2)]
    public void CheckParams(int mask, int expectedLevel, int expectedHashIndex)
    {
        LevelMask levelMask = new(mask);

        Assert.Equal(mask, levelMask.Mask);
        Assert.Equal(expectedLevel, levelMask.Level);
        Assert.Equal(expectedHashIndex, levelMask.HashIndex);
    }

    [Fact]
    public void DefaultValue()
    {
        LevelMask levelMask = new();
        Assert.Equal(0, levelMask.Mask);
        Assert.Equal(0, levelMask.Level);
        Assert.Equal(0, levelMask.HashIndex);

        levelMask = default;
        Assert.Equal(0, levelMask.Mask);
        Assert.Equal(0, levelMask.Level);
        Assert.Equal(0, levelMask.HashIndex);
    }
}