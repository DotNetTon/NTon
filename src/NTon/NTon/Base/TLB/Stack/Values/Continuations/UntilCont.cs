using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_until$110000 body:^VmCont after:^VmCont = VmCont")]
public record UntilCont : VmContinuation
{
    internal const byte OpCode = 0b110000;
    public required VmContinuation Body { get; init; }
    public required VmContinuation After { get; init; }

    /// <inheritdoc/>
    public UntilCont() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal UntilCont(ref CellSlice slice) : base(ref slice)
    {
        Body = slice.LoadRef<VmContinuation>();
        After = slice.LoadRef<VmContinuation>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 6);
        builder.StoreRefSchema(Body);
        builder.StoreRefSchema(After);
    }
}