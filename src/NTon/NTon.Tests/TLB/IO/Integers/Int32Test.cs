using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class Int32Test : BaseIntegerTest<int>
{
    protected override void StoreFunc(ref CellBuilder builder, int value, int bitsCount)
        => builder.StoreInt32(value, bitsCount);
    protected override int LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadInt32(bitsCount);
    protected override int PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadInt32(bitsCount);

    [Theory]
    [InlineData(2147483000, new byte[] { 0x7F, 0xFF, 0xFD, 0x78 })]
    public void FullPositive(int value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(-2147483000, new byte[] { 0x80, 0x00, 0x02, 0x88 })]
    public void FullNegative(int value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(-1500000, new byte[] { 0xFF, 0xFD, 0x23, 0x94, 0x10 }, 0, 3)]
    public override void ShiftedFull(int value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(125, new byte[] { 0x7D })]
    public void OneBytePositive(int value, byte[] compareData) => base.OneByte(value, compareData, 0, 0);

    [Theory]
    [InlineData(-125, new byte[] { 0x83 })]
    public void OneByteNegative(int value, byte[] compareData) => base.OneByte(value, compareData, 0, 0);

    [Theory]
    [InlineData(125000000, new byte[] { 0x0E, 0xE6, 0xB2, 0x81 }, 31, 0)]
    public override void Partial(int value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(125000000, new byte[] { 0xE1, 0xDC, 0xD6, 0x50, 0x20 }, 31, 3)]
    public override void ShiftedPartial(int value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(125000000, new byte[] { }, 31, 3)]
    public override void Preload(int value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}