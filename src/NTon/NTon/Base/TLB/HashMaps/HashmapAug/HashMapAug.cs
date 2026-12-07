using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

public class HashMapAug<TKey, TValue, TExtra> : Hm<TKey, TValue>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
    where TExtra : IDeserializableTLBSchema<TExtra>
{
    public List<TExtra> Extra { get; } = [];

    /// <inheritdoc/>
    public HashMapAug(int keySize) : base(keySize) { }

    /// <inheritdoc/>
    public HashMapAug(int keySize, int capacity) : base(keySize, capacity) { }

    /// <inheritdoc/>
    public HashMapAug(ICollection<KeyValuePair<TKey, TValue>> values, int keySize) : base(values, keySize) { }

    /// <inheritdoc/>
    public HashMapAug(ref CellSlice slice, int keySize) : base(ref slice, keySize) { }
    public override int GetPayloadSize() => -1;
    protected override void SerializeRoot(ref CellBuilder builder) { }
    protected override void DeserializeLeaf(ref CellSlice slice, ref CellBuilder keyBuilder)
    {
        AddExtra(slice.Load<TExtra>());
        base.DeserializeLeaf(ref slice, ref keyBuilder);
    }
    protected override void DeserializeFork(ref CellSlice slice, ref CellBuilder keyBuilder, int m)
    {
        base.DeserializeFork(ref slice, ref keyBuilder, m);
        AddExtra(slice.Load<TExtra>());
    }
    /*protected override void DeserializeRoot(ref CellSlice slice)
    {
        HmKey hmKey = KeyInfo;
        CellBuilder keyBuilder = CreateKeyBuilder();
        HashMapAugBranch<TKey, TValue, TExtra> branch = new(ref slice, ref keyBuilder, ref hmKey);

        WalkBranch(branch);
    }
    private void WalkBranch(HashMapAugBranch<TKey, TValue, TExtra>? branch)
    {
        if (branch == null)
            return;

        if (branch.Node is HashMapAugNodeFork<TKey, TValue, TExtra> fork)
        {
            AddExtra(fork.Extra);
            WalkBranch(fork.Left);
            WalkBranch(fork.Right);
        }
        else if (branch.Node is HashMapAugNodeLeaf<TKey, TValue, TExtra> leaf)
        {
            AddExtra(leaf.Extra);
            Add(leaf.Key, leaf.Value);
        }
    }*/
    protected void AddExtra(TExtra? extraValue)
    {
        if (extraValue == null)
            return;

        Extra.Add(extraValue);
    }
}