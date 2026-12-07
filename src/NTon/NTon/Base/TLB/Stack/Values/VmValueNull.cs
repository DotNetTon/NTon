using NTon.TLB;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// A stack value that stores a null value.
/// </summary>
[TLBSchema("vm_stk_null#00 = VmStackValue")]
public record VmValueNull : TLBSchema, IVmStackValue
{
    internal const byte OpCode = 0x00;

    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static VmValueNull Instance { get; } = new();
    public override int GetPayloadSize() => 16;
    public override void Serialize(ref CellBuilder builder) => builder.StoreUInt8(OpCode);
}