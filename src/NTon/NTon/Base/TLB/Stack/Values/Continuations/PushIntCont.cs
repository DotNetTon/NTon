using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_pushint$1111 value:int32 next:^VmCont = VmCont")]
public record PushIntCont : VmContinuation
{
    internal const byte OpCode = 0b1111;
    public int Value { get; init; }
    public required VmContinuation Next { get; init; }

    /// <inheritdoc/>
    public PushIntCont() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal PushIntCont(ref CellSlice slice) : base(ref slice)
    {
        Value = slice.LoadInt32();
        Next = slice.LoadRef<VmContinuation>();
    }
    public override int GetPayloadSize() => 36;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreInt32(Value);
        builder.StoreRefSchema(Next);
    }
}