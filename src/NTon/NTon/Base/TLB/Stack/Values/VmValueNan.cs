using NTon.TLB;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// A stack value that stores the NaN (Not a Number) value.
/// </summary>
[TLBSchema("vm_stk_nan#02ff = VmStackValue")]
public record VmValueNan : TLBSchema, IVmStackValue
{
    internal const byte OpCode = 0x02;
    internal const byte OpCodeSuffix = 0xFF;

    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static VmValueNan Instance { get; } = new();
    public override int GetPayloadSize() => 16;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8(OpCodeSuffix);
    }
}