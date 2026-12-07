using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_again$110001 body:^VmCont = VmCont")]
public record AgainCont : VmContinuation
{
    internal const byte OpCode = 0b110001;
    public required VmContinuation Body { get; init; }

    /// <inheritdoc/>
    public AgainCont() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal AgainCont(ref CellSlice slice) : base(ref slice) => Body = slice.LoadRef<VmContinuation>();
    public override int GetPayloadSize() => 6;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 6);
        builder.StoreRefSchema(Body);
    }
}