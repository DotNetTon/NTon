using MissingValues;
using NTon.TLB;

namespace NTon.Tests.CellsTest.IO;

public class Int256Test : BaseIntegerTest<Int256>
{
    protected override void StoreFunc(ref CellBuilder builder, Int256 value, int bitsCount)
        => builder.StoreInt256(value, bitsCount);
    protected override Int256 LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadInt256(bitsCount);
    protected override Int256 PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadInt256(bitsCount);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "57896044618658097711785492504343953926634992332820282019728792003956564000000",
        "7FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF37D00",
        0,
        0
    )]
    public void FullPositive(Int256 value, byte[] compareData, int _1, int _2)
        => FullNumber(value, compareData, _1, _2);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "-57896044618658097711785492504343953926634992332820282019728792003956564000000",
        "80000000000000000000000000000000000000000000000000000000000C8300",
        0,
        0
    )]
    public void FullNegative(Int256 value, byte[] compareData, int _1, int _2)
        => FullNumber(value, compareData, _1, _2);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "-1067683291759498456609025668877331537080633803598755777649",
        "FFFFFFFFFFFFFFFFFA8E9BB8D6E098C6CB53DC23FF6061C0431789D31CDD8671F0",
        0,
        3
    )]
    public override void ShiftedFull(Int256 value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [MemberData(nameof(GetTestData), "125", "7D", 0, 0)]
    public void OneBytePositive(Int256 value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [MemberData(nameof(GetTestData), "-125", "83", 0, 0)]
    public void OneByteNegative(Int256 value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "-1067683291759498456609025668877331537080633803598755777649",
        "FFFFA8E9BB8D6E098C6CB53DC23FF6061C0431789D31CDD8671F",
        207,
        0
    )]
    public override void Partial(Int256 value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "-1067683291759498456609025668877331537080633803598755777649",
        "FFFFF51D3771ADC1318D96A7B847FEC0C380862F13A639BB0CE3E0",
        207,
        3
    )]
    public override void ShiftedPartial(Int256 value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "-1067683291759498456609025668877331537080633803598755777649",
        "00",
        207,
        3
    )]
    public override void Preload(Int256 value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}