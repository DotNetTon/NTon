using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class Int64Test : BaseIntegerTest<long>
{
    protected override void StoreFunc(ref CellBuilder builder, long value, int bitsCount)
        => builder.StoreInt64(value, bitsCount);
    protected override long LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadInt64(bitsCount);
    protected override long PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadInt64(bitsCount);

    [Theory]
    [InlineData(9223372036854775000, new byte[] { 0x7F, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFC, 0xD8 })]
    public void FullPositive(long value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(-9223372036854775000, new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x03, 0x28 })]
    public void FullNegative(long value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(-15000000000, new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0x90, 0x3D, 0xC5, 0x40, 0x10 }, 0, 3)]
    public override void ShiftedFull(long value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(125, new byte[] { 0x7D })]
    public void OneBytePositive(long value, byte[] compareData) => base.OneByte(value, compareData, 0, 0);

    [Theory]
    [InlineData(-125, new byte[] { 0x83 })]
    public void OneByteNegative(long value, byte[] compareData) => base.OneByte(value, compareData, 0, 0);

    [Theory]
    [InlineData(1250000000000, new byte[] { 0x00, 0x00, 0x02, 0x46, 0x13, 0x9C, 0xA8, 0x01 }, 63, 0)]
    public override void Partial(long value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(1250000000000, new byte[] { 0xE0, 0x00, 0x00, 0x48, 0xC2, 0x73, 0x95, 0x00, 0x20 }, 63, 3)]
    public override void ShiftedPartial(long value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(1250000000000, new byte[] { }, 63, 3)]
    public override void Preload(long value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}