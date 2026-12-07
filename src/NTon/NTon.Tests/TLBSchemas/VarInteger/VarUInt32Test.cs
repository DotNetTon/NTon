using NTon.Base.TLB.VarInteger;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.Tests.TLBSchemas;

public class VarUInt32Test : VarIntegerTest<VarUInt32, NativeUInt256>
{
    protected override int N => 32;
    protected override int Len => 5;
    protected override NativeUInt256 MinValue => NativeUInt256.Zero;
    protected override NativeUInt256 MaxValue => NativeUInt256.Parse("452312848583266388373324160190187140051835877600158453279131187530910662655");
    protected override byte[] ZeroPayload => [0b00000100];
    protected override NativeUInt256 CellValue => NativeUInt256.Parse("1067683291759498456609025668877331537080633803598755777649");
    protected override int CellLenValue => 24;
    protected override byte[] CellPayload => Convert.FromHexString("C15C5911CA47D9CE4D2B08F70027E78FEF3A1D8B38C89E638C");
    protected override int CellBitsCount => 197;
}