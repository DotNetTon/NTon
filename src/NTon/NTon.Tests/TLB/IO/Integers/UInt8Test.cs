using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class UInt8Test : BaseIntegerTest<byte>
{
    protected override void StoreFunc(ref CellBuilder builder, byte value, int bitsCount)
        => builder.StoreUInt8(value, bitsCount);
    protected override byte LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadUInt8(bitsCount);
    protected override byte PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadUInt8(bitsCount);

    [Theory]
    [InlineData(0xFE, new byte[] { 0xFE })]
    public void Full(byte value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(0b01111101, new byte[] { 0b11101111, 0b10110000 }, 0, 3)]
    public override void ShiftedFull(byte value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(0b00001101, new byte[] { 0b01101100 }, 5, 0)]
    public override void Partial(byte value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(0b00001101, new byte[] { 0b11101101 }, 5, 3)]
    public override void ShiftedPartial(byte value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(0b00001101, new byte[] { }, 5, 3)]
    public override void Preload(byte value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}