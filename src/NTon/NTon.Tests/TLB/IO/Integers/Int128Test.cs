using NTon.TLB;
using NativeInt128 = System.Int128;

namespace NTon.Tests.CellsTest.IO;

public class Int128Test : BaseIntegerTest<NativeInt128>
{
    protected override void StoreFunc(ref CellBuilder builder, NativeInt128 value, int bitsCount)
        => builder.StoreInt128(value, bitsCount);
    protected override NativeInt128 LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadInt128(bitsCount);
    protected override NativeInt128 PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadInt128(bitsCount);

    [Theory]
    [MemberData(nameof(GetTestData), "1329227995784915872903807060280000000", "00FFFFFFFFFFFFFFFFFFFFFFFFFABE00", 0, 0)]
    public void FullPositive(NativeInt128 value, byte[] compareData, int _1, int _2)
        => FullNumber(value, compareData, _1, _2);

    [Theory]
    [MemberData(nameof(GetTestData), "-1329227995784915872903807060280000000", "FF000000000000000000000000054200", 0, 0)]
    public void FullNegative(NativeInt128 value, byte[] compareData, int _1, int _2)
        => FullNumber(value, compareData, _1, _2);

    [Theory]
    [MemberData(nameof(GetTestData), "1329227995784915872903807060280000000", "E01FFFFFFFFFFFFFFFFFFFFFFFFF57C010", 0, 3)]
    public override void ShiftedFull(NativeInt128 value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [MemberData(nameof(GetTestData), "125", "7D", 0, 0)]
    public void OneBytePositive(NativeInt128 value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [MemberData(nameof(GetTestData), "-125", "83", 0, 0)]
    public void OneByteNegative(NativeInt128 value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [MemberData(nameof(GetTestData), "13292279957849158729038070602800000", "051EB851EB851EB851EB851EB83701", 119, 0)]
    public override void Partial(NativeInt128 value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [MemberData(nameof(GetTestData), "13292279957849158729038070602800000", "E0A3D70A3D70A3D70A3D70A3D706E020", 119, 3)]
    public override void ShiftedPartial(NativeInt128 value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [MemberData(nameof(GetTestData), "13292279957849158729038070602800000", "00", 119, 3)]
    public override void Preload(NativeInt128 value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}