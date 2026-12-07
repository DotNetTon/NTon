using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.HashMaps;

public abstract record HmBranch<TKey, TValue> : ITLBSchema
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
{
    public int M { get; }
    public HmLabel Label { get; }
    protected HmBranch(HmDictionarySlice<TValue> hm, ref HmKey keyInfo)
    {
        Label = HmLabel.Select(hm.Keys, ref keyInfo);
        M = keyInfo.Bits - Label.Length;
    }
    protected HmBranch(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo)
    {
        Label = HmLabel.Deserialize(ref slice, ref keyBuilder, ref keyInfo);
        M = keyInfo.Bits - Label.Length;
    }
    public int GetPayloadSize() => -1;
    public abstract void Serialize(ref CellBuilder builder);
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    protected static TKey LoadKey(ref CellBuilder keyBuilder)
    {
        CellSlice keySlice = keyBuilder.ToSlice();
        TKey instance = keySlice.Load<TKey>();
        keySlice.EndParse();

        return instance;
    }
}