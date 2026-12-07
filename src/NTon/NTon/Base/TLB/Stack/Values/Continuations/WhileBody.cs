using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_while_body$110011 cond:^VmCont body:^VmCont after:^VmCont = VmCont")]
public record WhileBody : VmContinuation
{
    internal const byte OpCode = 0b110011;
    public required VmContinuation Condition { get; init; }
    public required VmContinuation Body { get; init; }
    public required VmContinuation After { get; init; }

    /// <inheritdoc/>
    public WhileBody() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal WhileBody(ref CellSlice slice) : base(ref slice)
    {
        Condition = slice.LoadRef<VmContinuation>();
        Body = slice.LoadRef<VmContinuation>();
        After = slice.LoadRef<VmContinuation>();
    }
    public override int GetPayloadSize() => 6;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 6);
        builder.StoreRefSchema(Condition);
        builder.StoreRefSchema(Body);
        builder.StoreRefSchema(After);
    }
}