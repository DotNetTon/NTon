using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

public class HashMap<TKey, TValue> : Hm<TKey, TValue>, IEquatable<HashMap<TKey, TValue>>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
{
    /// <inheritdoc/>
    public HashMap(int keySize) : base(keySize) { }

    /// <inheritdoc/>
    public HashMap(int keySize, int capacity) : base(keySize, capacity) { }

    /// <inheritdoc/>
    public HashMap(ICollection<KeyValuePair<TKey, TValue>> values, int keySize) : base(values, keySize) { }

    /// <inheritdoc/>
    public HashMap(ref CellSlice slice, int keySize) : base(ref slice, keySize) { }
    public override int GetPayloadSize() => -1;
    /*protected override void DeserializeBranches(ref CellSlice slice)
    {
        HmKey hmKey = KeyInfo;
        CellBuilder keyBuilder = CreateKeyBuilder();
        HashMapBranch<TKey, TValue> branch = new(ref slice, ref keyBuilder, ref hmKey);

        WalkBranch(branch);
    }
    protected virtual void WalkBranch(HashMapBranch<TKey, TValue>? branch)
    {
        if (branch is null)
            return;

        if (branch.Node is HashMapNodeFork<TKey, TValue> fork)
        {
            WalkBranch(fork.Left);
            WalkBranch(fork.Right);
        }
        else if (branch.Node is HashMapNodeLeaf<TKey, TValue> leaf)
        {
            Add(leaf.Key, leaf.Value);
        }
    }*/
    public bool Equals(HashMap<TKey, TValue>? other) => base.Equals(other);
    public override bool Equals(object? obj) => Equals(obj as HashMap<TKey, TValue>);
    public override int GetHashCode() => base.GetHashCode();
}