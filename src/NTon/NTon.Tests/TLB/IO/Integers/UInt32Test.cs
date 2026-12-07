using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class UInt32Test : BaseIntegerTest<uint>
{
    protected override void StoreFunc(ref CellBuilder builder, uint value, int bitsCount)
        => builder.StoreUInt32(value, bitsCount);
    protected override uint LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadUInt32(bitsCount);
    protected override uint PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadUInt32(bitsCount);

    [Theory]
    [InlineData(4294967000, new byte[] { 0xFF, 0xFF, 0xFE, 0xD8 })]
    public void Full(uint value, byte[] compareData) => FullNumber(value, compareData, 0, 0);

    [Theory]
    [InlineData(4294967000, new byte[] { 0xFF, 0xFF, 0xFF, 0xDB, 0x10 }, 0, 3)]
    public override void ShiftedFull(uint value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [InlineData(250, new byte[] { 0xFA }, 0, 0)]
    public override void OneByte(uint value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [InlineData(125000000, new byte[] { 0x0E, 0xE6, 0xB2, 0x81 }, 31, 0)]
    public override void Partial(uint value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [InlineData(125000000, new byte[] { 0xE1, 0xDC, 0xD6, 0x50, 0x20 }, 31, 3)]
    public override void ShiftedPartial(uint value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [InlineData(125000000, new byte[] { }, 31, 3)]
    public override void Preload(uint value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}