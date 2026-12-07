using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("ahm_edge#_ {n:#} {X:Type} {Y:Type} {l:#} {m:#} " +
    "label:(HmLabel ~l n) {n = (~m) + l} " +
    "node:(HashmapAugNode m X Y) = HashmapAug n X Y"
)]
public record HashMapAugBranch<TKey, TValue, TExtra> : HmBranch<TKey, TValue>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
    where TExtra : IDeserializableTLBSchema<TExtra>
{
    public IHashMapAugNode<TKey, TValue, TExtra> Node { get; }
    public HashMapAugBranch(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo)
        : base(ref slice, ref keyBuilder, ref keyInfo)
    {
        Node = M == 0
            ? new HashMapAugNodeLeaf<TKey, TValue, TExtra>(LoadKey(ref keyBuilder), ref slice)
            : new HashMapAugNodeFork<TKey, TValue, TExtra>(ref slice, M, ref keyBuilder);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        throw new NotImplementedException();
    }
}