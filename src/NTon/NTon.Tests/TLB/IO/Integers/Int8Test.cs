using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class Int8Test : BaseIntegerTest<sbyte>
{
    protected override void StoreFunc(ref CellBuilder builder, sbyte value, int bitsCount)
        => builder.StoreInt8(value, bitsCount);
    protected override sbyte LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadInt8(bitsCount);
    protected override sbyte PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadInt8(bitsCount);

    [Theory]
    [InlineData(125, new byte[] { 0x7D })]
    public void FullPositive(sbyte value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(-125, new byte[] { 0x83 })]
    public void FullNegative(sbyte value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(0b01111101, new byte[] { 0b11101111, 0b10110000 }, 0, 3)]
    public override void ShiftedFull(sbyte value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(0b00001101, new byte[] { 0b01101100 }, 5, 0)]
    public override void Partial(sbyte value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(0b00001101, new byte[] { 0b11101101 }, 5, 3)]
    public override void ShiftedPartial(sbyte value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(0b00001101, new byte[] { }, 5, 3)]
    public override void Preload(sbyte value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}