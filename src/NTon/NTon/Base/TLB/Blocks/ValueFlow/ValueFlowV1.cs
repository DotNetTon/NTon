using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Blocks;

/// <inheritdoc cref="ValueFlow{T}"/>
[TLBSchema(0xB8E48DFB, "value_flow#b8e48dfb " +
    "^[ " +
    "from_prev_blk:CurrencyCollection " +
    "to_next_blk:CurrencyCollection " +
    "imported:CurrencyCollection " +
    "exported:CurrencyCollection " +
    "] " +
    "fees_collected:CurrencyCollection " +
    "^[ " +
    "fees_imported:CurrencyCollection " +
    "recovered:CurrencyCollection " +
    "created:CurrencyCollection " +
    "minted:CurrencyCollection " +
    "] = ValueFlow"
)]
public record ValueFlowV1 : ValueFlow<ValueFlowV1>, IDeserializableTLBSchema<ValueFlowV1>
{
    /// <inheritdoc/>
    public ValueFlowV1() { }

    /// <inheritdoc/>
    public ValueFlowV1(ref CellSlice slice) : base(ref slice)
    {
        CellSlice innerSlice1 = slice.LoadRef().BeginParse();

        FromPrevBlock = new(ref innerSlice1);
        ToNextBlock = new(ref innerSlice1);
        Imported = new(ref innerSlice1);
        Exported = new(ref innerSlice1);

        innerSlice1.EndParse();

        FeesCollected = new(ref slice);

        CellSlice innerSlice2 = slice.LoadRef().BeginParse();

        FeesImported = new(ref innerSlice2);
        Recovered = new(ref innerSlice2);
        Created = new(ref innerSlice2);
        Minted = new(ref innerSlice2);

        innerSlice2.EndParse();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);

        CellBuilder innerBuilder1 = Cell.BeginCell();
        innerBuilder1.StoreSchema(FromPrevBlock);
        innerBuilder1.StoreSchema(ToNextBlock);
        innerBuilder1.StoreSchema(Imported);
        innerBuilder1.StoreSchema(Exported);

        builder.StoreRef(innerBuilder1.EndCell());
        builder.StoreSchema(FeesCollected);

        CellBuilder innerBuilder2 = Cell.BeginCell();
        innerBuilder2.StoreSchema(FeesImported);
        innerBuilder2.StoreSchema(Recovered);
        innerBuilder2.StoreSchema(Created);
        innerBuilder2.StoreSchema(Minted);

        builder.StoreRef(innerBuilder2.EndCell());
    }
    static ValueFlowV1 IDeserializableTLBSchema<ValueFlowV1>.Deserialize(ref CellSlice slice) => new(ref slice);
}