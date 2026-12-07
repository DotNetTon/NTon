using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vm_stk_cont#06 cont:VmCont = VmStackValue")]
public record VmValueContinuation : TLBSchema, IVmStackValue
{
    internal const byte OpCode = 0x06;
    public required VmContinuation Continuation { get; init; }

    /// <inheritdoc/>
    public VmValueContinuation() { }

    [SetsRequiredMembers]
    public VmValueContinuation(VmContinuation continuation) => Continuation = continuation;

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public VmValueContinuation(ref CellSlice slice) => Continuation = slice.Load<VmContinuation>();
    public override int GetPayloadSize() => 8;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Continuation);
    }
}