using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("ahmn_leaf#_ {X:Type} {Y:Type} extra:Y value:X = HashmapAugNode 0 X Y")]
public record HashMapAugNodeLeaf<TKey, TValue, TExtra> : TLBSchema, IHashMapAugNode<TKey, TValue, TExtra>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
    where TExtra : IDeserializableTLBSchema<TExtra>
{
    public TKey Key { get; }
    public TExtra Extra { get; }
    public TValue Value { get; }
    public HashMapAugNodeLeaf(TKey key, TValue value, TExtra extra)
    {
        Key = key;
        Extra = extra;
        Value = value;
    }
    public HashMapAugNodeLeaf(TKey key, ref CellSlice slice)
    {
        Key = key;
        Extra = slice.Load<TExtra>();
        Value = slice.Load<TValue>();
    }
    public override int GetPayloadSize() => Extra.GetPayloadSize() + Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Extra);
        builder.StoreSchema(Value);
    }
}