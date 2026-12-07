using System.Diagnostics.CodeAnalysis;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.OutActions;

[TLBSchema("out_list_empty$_ = OutList 0")]
[TLBSchema("out_list$_ {n:#} prev:^(OutList n) action:OutAction = OutList (n + 1)")]
public record OutList : TLBSchema, IDeserializableTLBSchema<OutList>
{
    public required IReadOnlyList<IOutAction> Actions { get; set; }

    /// <inheritdoc/>
    public OutList() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OutList(ref CellSlice slice) : base(ref slice)
    {
        List<IOutAction> list = [];

        if (slice.BitsAvailable > 0)
        {
            while (slice.RefsAvailable > 0)
            {
                Cell cell = slice.LoadRef();

                list.Add(slice.Load<IOutAction>());

                if (!cell.IsEmpty())
                {
                    slice.EndParse();
                    slice = cell.BeginParse(slice.Context);
                }
            }
        }

        slice.EndParse();
        Actions = list.AsReadOnly();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        if (Actions.Count == 0)
        {
            builder.StoreRef(Cell.Empty);
        }
        else
        {
            Cell prev = Cell.Empty;

            for (int i = Actions.Count - 1; i >= 0; i--)
            {
                CellBuilder innerBuilder = Cell.BeginCell();
                innerBuilder.StoreRef(prev);
                innerBuilder.StoreSchema(Actions[i]);

                prev = innerBuilder.EndCell();
            }

            builder.StoreSlice(prev);
        }
    }
    public static OutList Deserialize(ref CellSlice slice) => new(ref slice);
}