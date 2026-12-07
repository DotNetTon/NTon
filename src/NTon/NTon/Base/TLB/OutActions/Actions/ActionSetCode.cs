using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.OutActions;

[TLBSchema(0xAD4DE08E, "action_set_code#ad4de08e new_code:^Cell = OutAction")]
public record ActionSetCode :
    OpCodeTLBSchema<ActionSetCode>,
    IOutAction,
    IDeserializableTLBSchema<ActionSetCode>
{
    public Cell NewCode { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public ActionSetCode() { }

    /// <inheritdoc/>
    internal ActionSetCode(ref CellSlice slice) => NewCode = slice.LoadRef();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreRef(NewCode);
    }
    public static ActionSetCode Deserialize(ref CellSlice slice) => new(ref slice);
}