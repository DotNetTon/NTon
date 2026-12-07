using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("hmn_fork#_ {n:#} {X:Type} " +
    "left:^(Hashmap n X) " +
    "right:^(Hashmap n X) " +
    "= HashmapNode (n + 1) X"
)]
public record HashMapNodeFork<TKey, TValue> : TLBSchema, IHashMapNode<TKey, TValue>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
{
    public HashMapBranch<TKey, TValue>? Left { get; }
    public HashMapBranch<TKey, TValue>? Right { get; }
    public HashMapNodeFork(HmDictionarySlice<TValue> hm, int n)
    {
        HmKey keyInfo = new(n - 1);
        hm.SliceByKeyBit(out HmDictionarySlice<TValue> left, out HmDictionarySlice<TValue> right);

        Left = new(left, ref keyInfo);
        Right = new(right, ref keyInfo);
    }
    public HashMapNodeFork(ref CellSlice slice, int n, ref CellBuilder keyBuilder)
    {
        HmKey keyInfo = new(n - 1);

        Left = DeserializeBranch(ref slice, ref keyBuilder, ref keyInfo, false);
        Right = DeserializeBranch(ref slice, ref keyBuilder, ref keyInfo, true);
    }
    public override int GetPayloadSize() => 0;
    public override void Serialize(ref CellBuilder builder)
    {
        if (Left is not null)
            builder.StoreRefSchema(Left);

        if (Right is not null)
            builder.StoreRefSchema(Right);
    }
    private static HashMapBranch<TKey, TValue>? DeserializeBranch(
        ref CellSlice slice,
        ref CellBuilder keyBuilder,
        ref HmKey keyInfo,
        bool bitValue
    )
    {
        Cell cell = slice.LoadRef();

        if (cell.IsExotic)
            return null;

        CellSlice innerSlice = cell.BeginParse(slice.Context);
        CellBuilder forkKeyBuilder = keyBuilder.Clone();
        forkKeyBuilder.StoreBit(bitValue);

        HashMapBranch<TKey, TValue> branch = new(ref innerSlice, ref forkKeyBuilder, ref keyInfo);

        innerSlice.EndParse();

        return branch;
    }
}