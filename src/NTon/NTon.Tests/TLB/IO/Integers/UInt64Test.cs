using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class UInt64Test : BaseIntegerTest<ulong>
{
    protected override void StoreFunc(ref CellBuilder builder, ulong value, int bitsCount)
        => builder.StoreUInt64(value, bitsCount);
    protected override ulong LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadUInt64(bitsCount);
    protected override ulong PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadUInt64(bitsCount);

    [Theory]
    [InlineData(18446744073709551000, new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFD, 0x98 })]
    public void Full(ulong value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(18446744073709551000, new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xB3, 0x10 }, 0, 3)]
    public override void ShiftedFull(ulong value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(250, new byte[] { 0xFA }, 0, 0)]
    public override void OneByte(ulong value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [InlineData(1250000000000, new byte[] { 0x00, 0x00, 0x02, 0x46, 0x13, 0x9C, 0xA8, 0x01 }, 63, 0)]
    public override void Partial(ulong value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(1250000000000U, new byte[] { 0xE0, 0x00, 0x00, 0x48, 0xC2, 0x73, 0x95, 0x00, 0x20 }, 63, 3)]
    public override void ShiftedPartial(ulong value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(1250000000000U, new byte[] { }, 63, 3)]
    public override void Preload(ulong value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}