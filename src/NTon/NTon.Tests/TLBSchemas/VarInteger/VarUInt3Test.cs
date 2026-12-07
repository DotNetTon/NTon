using NTon.Base.TLB.VarInteger;

namespace NTon.Tests.TLBSchemas;

public class VarUInt3Test : VarIntegerTest<VarUInt3, ushort>
{
    protected override int N => 3;
    protected override int Len => 2;
    protected override ushort MinValue => 0;
    protected override ushort MaxValue => 65535;
    protected override byte[] ZeroPayload => [0b00100000];
    protected override ushort CellValue => 53;
    protected override int CellLenValue => 1;
    protected override byte[] CellPayload => [0b01001101, 0b01100000];
    protected override int CellBitsCount => 10;
}