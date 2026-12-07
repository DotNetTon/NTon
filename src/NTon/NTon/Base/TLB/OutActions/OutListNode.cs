using System.Diagnostics.CodeAnalysis;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.OutActions;

[TLBSchema("out_list_node$_ prev:^Cell action:OutAction = OutListNode")]
public record OutListNode : TLBSchema, IDeserializableTLBSchema<OutListNode>
{
    public Cell Prev { get; init; } = Cell.Empty;
    public required IOutAction Action { get; init; }

    /// <inheritdoc/>
    public OutListNode() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OutListNode(ref CellSlice slice) : base(ref slice)
    {
        Prev = slice.LoadRef();
        Action = slice.Load<IOutAction>();
    }
    public override int GetPayloadSize() => Action.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreRef(Prev);
        builder.StoreSchema(Action);
    }
    public static OutListNode Deserialize(ref CellSlice slice) => new(ref slice);
}