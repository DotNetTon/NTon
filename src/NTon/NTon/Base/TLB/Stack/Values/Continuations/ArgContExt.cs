using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_envelope$01 cdata:VmControlData next:^VmCont = VmCont")]
public record ArgContExt : VmContinuation
{
    internal const byte OpCode = 0b01;
    public required VmControlData ControlData { get; init; }
    public required VmContinuation Next { get; init; }

    /// <inheritdoc/>
    public ArgContExt() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ArgContExt(ref CellSlice slice) : base(ref slice)
    {
        ControlData = new(ref slice);
        Next = slice.LoadRef<VmContinuation>();
    }
    public override int GetPayloadSize() => 2 + ControlData.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2);
        builder.StoreSchema(ControlData);
        builder.StoreRefSchema(Next);
    }
}