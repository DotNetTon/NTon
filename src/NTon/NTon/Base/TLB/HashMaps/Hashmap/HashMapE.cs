using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("hme_empty$0 {n:#} {X:Type} = HashmapE n X")]
[TLBSchema("hme_root$1 {n:#} {X:Type} root:^(Hashmap n X) = HashmapE n X")]
public class HashMapE<TKey, TValue> : HashMap<TKey, TValue>, IEquatable<HashMapE<TKey, TValue>>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
{
    /// <inheritdoc/>
    public HashMapE(int keySize) : base(keySize) { }

    /// <inheritdoc/>
    public HashMapE(int keySize, int capacity) : base(keySize, capacity) { }

    /// <inheritdoc/>
    public HashMapE(ICollection<KeyValuePair<TKey, TValue>> values, int keySize) : base(values, keySize) { }

    /// <inheritdoc/>
    public HashMapE(ref CellSlice slice, int keySize) : base(ref slice, keySize) { }
    public override int GetPayloadSize() => 1;
    public override void Deserialize(ref CellSlice slice) => DeserializeEdge(ref slice);
    public override void Serialize(ref CellBuilder builder) => SerializeEdge(ref builder);
    public bool Equals(HashMapE<TKey, TValue>? other) => base.Equals(other);
    public override bool Equals(object? obj) => Equals(obj as HashMapE<TKey, TValue>);
    public override int GetHashCode() => base.GetHashCode();
}