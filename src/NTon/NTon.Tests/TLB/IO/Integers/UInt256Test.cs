using NTon.TLB;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.Tests.CellsTest.IO;

public class UInt256Test : BaseIntegerTest<NativeUInt256>
{
    protected override void StoreFunc(ref CellBuilder builder, NativeUInt256 value, int bitsCount)
        => builder.StoreUInt256(value, bitsCount);
    protected override NativeUInt256 LoadFunc(ref CellSlice slice, int bitsCount)
        => slice.LoadUInt256(bitsCount);
    protected override NativeUInt256 PreloadFunc(ref CellSlice slice, int bitsCount)
        => slice.PreloadUInt256(bitsCount);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "115792089237316195423570985008687907853269984665640564039457584007913129000000",
        "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF63C40",
        0,
        0
    )]
    public void Full(NativeUInt256 value, byte[] compareData, int _1, int _2)
        => FullNumber(value, compareData, _1, _2);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "115792089237316195423570985008687907853269984665640564039457584007913129000000",
        "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEC78810",
        0,
        3
    )]
    public override void ShiftedFull(NativeUInt256 value, byte[] compareData, int _, int skipCount)
        => base.ShiftedFull(value, compareData, _, skipCount);

    [Theory]
    [MemberData(nameof(GetTestData), "250", "FA", 0, 0)]
    public override void OneByte(NativeUInt256 value, byte[] compareData, int _1, int _2)
        => base.OneByte(value, compareData, _1, _2);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "205687001981858995770914538793999935791304902570393884162798479",
        "00003FFFEA3A6EE35B82631B2D4F708FFD8187010C5E274C737619C7C0",
        225,
        0
    )]
    public override void Partial(NativeUInt256 value, byte[] compareData, int bitsCount, int _)
        => base.Partial(value, compareData, bitsCount, _);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "205687001981858995770914538793999935791304902570393884162798479",
        "E00007FFFD474DDC6B704C6365A9EE11FFB030E0218BC4E98E6EC338F8",
        225,
        3
    )]
    public override void ShiftedPartial(NativeUInt256 value, byte[] compareData, int bitsCount, int skipCount)
        => base.ShiftedPartial(value, compareData, bitsCount, skipCount);

    [Theory]
    [MemberData(
        nameof(GetTestData),
        "205687001981858995770914538793999935791304902570393884162798479",
        "00",
        225,
        3
    )]
    public override void Preload(NativeUInt256 value, byte[] compareData, int bitsCount, int skipCount)
        => base.Preload(value, compareData, bitsCount, skipCount);
}