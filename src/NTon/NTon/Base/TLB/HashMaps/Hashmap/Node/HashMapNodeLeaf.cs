using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("hmn_leaf#_ {X:Type} value:X = HashmapNode 0 X")]
public record HashMapNodeLeaf<TKey, TValue> : TLBSchema, IHashMapNode<TKey, TValue>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }
    public HashMapNodeLeaf(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
    public HashMapNodeLeaf(TKey key, ref CellSlice slice)
    {
        Key = key;
        Value = slice.Load<TValue>();
    }
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
}