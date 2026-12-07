using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_std$00 cdata:VmControlData code:VmCellSlice = VmCont")]
public record OrdCont : VmContinuation, IDeserializableTLBSchema<OrdCont>
{
    internal const byte OpCode = 0b00;
    public required VmControlData ControlData { get; init; }
    public required VmValueCellSlice Code { get; init; }

    /// <inheritdoc/>
    public OrdCont() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal OrdCont(ref CellSlice slice) : base(ref slice)
    {
        ControlData = new(ref slice);
        Code = new(ref slice);
    }
    public override int GetPayloadSize() => 2 + ControlData.GetPayloadSize() + Code.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2);
        builder.StoreSchema(ControlData);
        builder.StoreSchema(Code);
    }
    public static OrdCont Deserialize(ref CellSlice slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(2), ref slice);

        return new OrdCont(ref slice);
    }
}