using NTon.TLB;
using NativeUInt128 = System.UInt128;

namespace NTon.Tests.CellsTest.IO;

public class UInt128Test : BaseIntegerTest<NativeUInt128>
{
    protected override void StoreFunc(ref CellBuilder builder, NativeUInt128 value, int bitsCount)
        => builder.StoreUInt128(value, bitsCount);
    protected override NativeUInt128 LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadUInt128(bitsCount);
    protected override NativeUInt128 PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadUInt128(bitsCount);

    [Theory]
    [MemberData(nameof(GetTestData), "1329227995784915872903807060280000000", "00FFFFFFFFFFFFFFFFFFFFFFFFFABE00", 0, 0)]
    public void Full(NativeUInt128 value, byte[] compareData, int _1, int _2)
        => FullNumber(value, compareData, _1, _2);

    [Theory]
    [MemberData(nameof(GetTestData), "1329227995784915872903807060280000000", "E01FFFFFFFFFFFFFFFFFFFFFFFFF57C010", 0, 3)]
    public override void ShiftedFull(NativeUInt128 value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [MemberData(nameof(GetTestData), "250", "FA", 0, 0)]
    public override void OneByte(NativeUInt128 value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [MemberData(nameof(GetTestData), "13292279957849158729038070602800000", "051EB851EB851EB851EB851EB83701", 119, 0)]
    public override void Partial(NativeUInt128 value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [MemberData(nameof(GetTestData), "13292279957849158729038070602800000", "E0A3D70A3D70A3D70A3D70A3D706E020", 119, 3)]
    public override void ShiftedPartial(NativeUInt128 value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [MemberData(nameof(GetTestData), "13292279957849158729038070602800000", "00", 119, 3)]
    public override void Preload(NativeUInt128 value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}