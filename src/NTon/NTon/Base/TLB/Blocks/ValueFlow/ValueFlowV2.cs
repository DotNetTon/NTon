using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Blocks;

/// <inheritdoc cref="ValueFlow{T}"/>
[TLBSchema(0x3EBF98B7, "value_flow_v2#3ebf98b7 " +
    "^[ " +
    "from_prev_blk:CurrencyCollection " +
    "to_next_blk:CurrencyCollection " +
    "imported:CurrencyCollection " +
    "exported:CurrencyCollection " +
    "] " +
    "fees_collected:CurrencyCollection " +
    "burned:CurrencyCollection " +
    "^[ " +
    "fees_imported:CurrencyCollection " +
    "recovered:CurrencyCollection " +
    "created:CurrencyCollection " +
    "minted:CurrencyCollection " +
    "] = ValueFlow"
)]
public record ValueFlowV2 : ValueFlow<ValueFlowV2>, IDeserializableTLBSchema<ValueFlowV2>
{
    [JsonPropertyName("burned")]
    public CurrencyCollection Burned { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public ValueFlowV2() { }

    /// <inheritdoc/>
    public ValueFlowV2(ref CellSlice slice) : base(ref slice)
    {
        CellSlice innerSlice1 = slice.LoadRef().BeginParse();

        FromPrevBlock = new(ref innerSlice1);
        ToNextBlock = new(ref innerSlice1);
        Imported = new(ref innerSlice1);
        Exported = new(ref innerSlice1);

        innerSlice1.EndParse();

        FeesCollected = new(ref slice);
        Burned = new(ref slice);

        CellSlice innerSlice2 = slice.LoadRef().BeginParse();

        FeesImported = new(ref innerSlice2);
        Recovered = new(ref innerSlice2);
        Created = new(ref innerSlice2);
        Minted = new(ref innerSlice2);

        innerSlice2.EndParse();
    }
    public override int GetPayloadSize() => base.GetPayloadSize() + Burned.GetPayloadSize();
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
        builder.StoreSchema(Burned);

        CellBuilder innerBuilder2 = Cell.BeginCell();
        innerBuilder2.StoreSchema(FeesImported);
        innerBuilder2.StoreSchema(Recovered);
        innerBuilder2.StoreSchema(Created);
        innerBuilder2.StoreSchema(Minted);

        builder.StoreRef(innerBuilder2.EndCell());
    }
    static ValueFlowV2 IDeserializableTLBSchema<ValueFlowV2>.Deserialize(ref CellSlice slice) => new(ref slice);
}