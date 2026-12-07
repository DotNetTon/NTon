using NTon.Base.TLB.VarInteger;

namespace NTon.Tests.TLBSchemas;

public class VarUInt7Test : VarIntegerTest<VarUInt7, ulong>
{
    protected override int N => 7;
    protected override int Len => 3;
    protected override ulong MinValue => 0;
    protected override ulong MaxValue => 281474976710655;
    protected override byte[] ZeroPayload => [0b00010000];
    protected override ulong CellValue => 53;
    protected override int CellLenValue => 1;
    protected override byte[] CellPayload => [0b00100110, 0b10110000];
    protected override int CellBitsCount => 11;
}