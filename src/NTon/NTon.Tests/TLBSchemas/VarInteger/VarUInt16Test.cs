using NTon.Base.TLB.VarInteger;
using NativeUInt128 = System.UInt128;

namespace NTon.Tests.TLBSchemas;

public class VarUInt16Test : VarIntegerTest<VarUInt16, NativeUInt128>
{
    protected override int N => 16;
    protected override int Len => 4;
    protected override NativeUInt128 MinValue => NativeUInt128.Zero;
    protected override NativeUInt128 MaxValue => NativeUInt128.Parse("1329227995784915872903807060280344575");
    protected override byte[] ZeroPayload => [0b00001000];
    protected override NativeUInt128 CellValue => 531223439883591776;
    protected override int CellLenValue => 8;
    protected override byte[] CellPayload => [0x80, 0x75, 0xF4, 0x8E, 0x76, 0xE9, 0xF6, 0x06, 0x08];
    protected override int CellBitsCount => 68;
}