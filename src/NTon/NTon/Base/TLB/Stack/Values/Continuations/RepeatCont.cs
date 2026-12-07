using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_repeat$10100 count:uint63 body:^VmCont after:^VmCont = VmCont")]
public record RepeatCont : VmContinuation
{
    internal const byte OpCode = 0b10100;
    public ulong Count { get; init; }
    public required VmContinuation Body { get; init; }
    public required VmContinuation After { get; init; }

    /// <inheritdoc/>
    public RepeatCont() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal RepeatCont(ref CellSlice slice) : base(ref slice)
    {
        Count = slice.LoadUInt64(63);
        Body = slice.LoadRef<VmContinuation>();
        After = slice.LoadRef<VmContinuation>();
    }
    public override int GetPayloadSize() => 68;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 5);
        builder.StoreUInt64(Count, 63);
        builder.StoreRefSchema(Body);
        builder.StoreRefSchema(After);
    }
}