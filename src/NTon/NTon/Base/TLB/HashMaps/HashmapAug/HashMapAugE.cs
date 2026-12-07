using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("ahme_empty$0 {n:#} {X:Type} {Y:Type} extra:Y = HashmapAugE n X Y")]
[TLBSchema("ahme_root$1 {n:#} {X:Type} {Y:Type} root:^(HashmapAug n X Y) extra:Y = HashmapAugE n X Y")]
public class HashMapAugE<TKey, TValue, TExtra> : HashMapAug<TKey, TValue, TExtra>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
    where TExtra : IDeserializableTLBSchema<TExtra>
{
    public HashMapAugE(int keySize) : base(keySize) { }
    public HashMapAugE(int keySize, int capacity) : base(keySize, capacity) { }
    public HashMapAugE(ICollection<KeyValuePair<TKey, TValue>> values, int keySize) : base(values, keySize) { }
    public HashMapAugE(ref CellSlice slice, int keySize) : base(ref slice, keySize) { }
    public override int GetPayloadSize() => 1;
    public override void Deserialize(ref CellSlice slice)
    {
        DeserializeEdge(ref slice);
        AddExtra(slice.Load<TExtra>());
    }
    public override void Serialize(ref CellBuilder builder)
    {
        SerializeEdge(ref builder);
        builder.StoreSchema(Extra[0]);
    }
}