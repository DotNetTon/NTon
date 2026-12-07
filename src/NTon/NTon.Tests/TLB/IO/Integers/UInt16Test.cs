using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class UInt16Test : BaseIntegerTest<ushort>
{
    protected override void StoreFunc(ref CellBuilder builder, ushort value, int bitsCount)
        => builder.StoreUInt16(value, bitsCount);
    protected override ushort LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadUInt16(bitsCount);
    protected override ushort PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadUInt16(bitsCount);

    [Theory]
    [InlineData(65386, new byte[] { 0xFF, 0x6A })]
    public void Full(ushort value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(65386, new byte[] { 0xFF, 0xED, 0x50 }, 0, 3)]
    public override void ShiftedFull(ushort value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(250, new byte[] { 0xFA }, 0, 0)]
    public override void OneByte(ushort value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [InlineData(12500, new byte[] { 0b1100001, 0b10101001 }, 15, 0)]
    public override void Partial(ushort value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(12500, new byte[] { 0xEC, 0x35, 0x20 }, 15, 3)]
    public override void ShiftedPartial(ushort value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(12500, new byte[] { }, 15, 3)]
    public override void Preload(ushort value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}