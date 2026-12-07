using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class Int16Test : BaseIntegerTest<short>
{
    protected override void StoreFunc(ref CellBuilder builder, short value, int bitsCount)
        => builder.StoreInt16(value, bitsCount);
    protected override short LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadInt16(bitsCount);
    protected override short PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadInt16(bitsCount);

    [Theory]
    [InlineData(32700, new byte[] { 0x7F, 0xBC })]
    public void FullPositive(short value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(-32700, new byte[] { 0x80, 0x44 })]
    public void FullNegative(short value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(-150, new byte[] { 0xFF, 0xED, 0x50 }, 0, 3)]
    public override void ShiftedFull(short value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(125, new byte[] { 0x7D })]
    public void OneBytePositive(short value, byte[] compareData) => base.OneByte(value, compareData, 0, 0);

    [Theory]
    [InlineData(-125, new byte[] { 0x83 })]
    public void OneByteNegative(short value, byte[] compareData) => base.OneByte(value, compareData, 0, 0);

    [Theory]
    [InlineData(12500, new byte[] { 0b1100001, 0b10101001 }, 15, 0)]
    public override void Partial(short value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(12500, new byte[] { 0xEC, 0x35, 0x20 }, 15, 3)]
    public override void ShiftedPartial(short value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(12500, new byte[] { }, 15, 3)]
    public override void Preload(short value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}