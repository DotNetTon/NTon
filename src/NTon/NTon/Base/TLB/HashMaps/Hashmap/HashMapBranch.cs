using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("hm_edge#_ {n:#} {X:Type} {l:#} {m:#} " +
    "label:(HmLabel ~l n) {n = (~m) + l} " +
    "node:(HashmapNode m X) " +
    "= Hashmap n X"
)]
public record HashMapBranch<TKey, TValue> : HmBranch<TKey, TValue>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
{
    public IHashMapNode<TKey, TValue> Node { get; }
    public HashMapBranch(HmDictionarySlice<TValue> hm, ref HmKey keyInfo) : base(hm, ref keyInfo)
    {
        Node = hm.Count switch
        {
            1 => new HashMapNodeLeaf<TKey, TValue>(default!, hm.Values[0]),
            > 1 => new HashMapNodeFork<TKey, TValue>(hm, M),
            _ => throw new Exception("Invalid HashMapBranch: empty segment.")
        };
    }
    public HashMapBranch(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo)
        : base(ref slice, ref keyBuilder, ref keyInfo)
    {
        Node = M == 0
            ? new HashMapNodeLeaf<TKey, TValue>(LoadKey(ref keyBuilder), ref slice)
            : new HashMapNodeFork<TKey, TValue>(ref slice, M, ref keyBuilder);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Label);
        builder.StoreSchema(Node);
    }
}