using System.Buffers;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.HashMaps;

public abstract class Hm<TKey, TValue> : IDictionary<TKey, TValue>, IEquatable<Hm<TKey, TValue>>, IHashMap
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
{
    public HmKey KeyInfo { get; }
    public bool IsReadOnly { get; protected set; }
    public int Count => _values.Count;
    public TValue this[TKey key] { get => _values[key]; set => _values[key] = value; }
    public ICollection<TKey> Keys => _values.Keys;
    public ICollection<TValue> Values => _values.Values;

    private readonly Dictionary<TKey, TValue> _values;
    private readonly HmDictionary<TValue> _slices;

    /// <param name="keySize">The size of a hashmap key in bits.</param>
    /// <param name="capacity">The initial number of elements that the hashmap can contain.</param>
    protected Hm(int keySize, int capacity = 0)
    {
        KeyInfo = new(keySize);
        _values = new(capacity);
        _slices = new(capacity);
    }

    /// <param name="values"></param>
    /// <param name="keySize">The size of a hashmap key in bits.</param>
    protected Hm(ICollection<KeyValuePair<TKey, TValue>> values, int keySize)
    {
        KeyInfo = new(keySize);
        _values = new(values);
        _slices = new(values.Count);
    }

    /// <param name="slice">The cell slice.</param>
    /// <param name="keySize">The size of a hashmap key in bits.</param>
    protected Hm(ref CellSlice slice, int keySize) : this(keySize) => Deserialize(ref slice);
    protected virtual void SerializeEdge(ref CellBuilder builder)
    {
        if (Count == 0)
        {
            builder.StoreBit(false);
        }
        else
        {
            CellBuilder innerBuilder = Cell.BeginCell();
            SerializeRoot(ref innerBuilder);

            builder.StoreBit(true);
            builder.StoreRef(innerBuilder.EndCell());
        }
    }
    protected virtual void SerializeRoot(ref CellBuilder builder)
    {
        if (Count == 0)
            throw new CellBuilderException("Can't serialize empty hashmap.", ref builder);

        HmKey hmKey = KeyInfo;
        byte[] buffer = ArrayPool<byte>.Shared.Rent(hmKey.Bytes * Count);
        int offset = 0;

        _slices.Clear();

        try
        {
            foreach (KeyValuePair<TKey, TValue> row in this)
            {
                ArraySegment<byte> data = new(buffer, offset, hmKey.Bytes);
                CellBuilder keyBuilder = new(data, hmKey.Bits, Span<Cell>.Empty);

                keyBuilder.StoreSchema(row.Key);
                keyBuilder.InternalEndCell();
                _slices.Add(new(data, hmKey.Bits), row.Value);
                offset += hmKey.Bytes;
            }

            _slices.Sort();
            SerializeNode(ref builder, new(_slices), ref hmKey);
            /*HashMapBranch<TKey, TValue> rootBranch = new(new(_slices), ref hmKey);
            builder.StoreSchema(rootBranch);*/
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
    protected virtual void SerializeNode(ref CellBuilder builder, HmDictionarySlice<TValue> hm, ref HmKey keyInfo)
    {
        HmLabel label = HmLabel.Select(hm.Keys, ref keyInfo);
        int m = keyInfo.Bits - label.Length;

        builder.StoreSchema(label);

        switch (hm.Count)
        {
            case 1: SerializeLeaf(ref builder, hm.Values[0]); break;
            case > 1: SerializeFork(ref builder, hm, m); break;
            default:
                throw new Exception("Invalid HashMapBranch: empty segment.");
        }
    }
    protected virtual void SerializeFork(ref CellBuilder builder, HmDictionarySlice<TValue> hm, int n)
    {
        HmKey keyInfo = new(n - 1);

        hm.SliceByKeyBit(out HmDictionarySlice<TValue> left, out HmDictionarySlice<TValue> right);
        SerializeBranch(ref builder, left, ref keyInfo);
        SerializeBranch(ref builder, right, ref keyInfo);
    }
    protected virtual void SerializeBranch(ref CellBuilder builder, HmDictionarySlice<TValue> hm, ref HmKey keyInfo)
    {
        CellBuilder innerBuilder = Cell.BeginCell();

        SerializeNode(ref innerBuilder, hm, ref keyInfo);
        builder.StoreRef(innerBuilder.EndCell());
    }
    protected virtual void SerializeLeaf(ref CellBuilder builder, TValue value) => builder.StoreSchema(value);
    protected virtual void DeserializeEdge(ref CellSlice slice)
    {
        if (IsReadOnly)
            throw new CellSliceException("HashMap already deserialized.", ref slice);

        IsReadOnly = true;

        if (!slice.LoadBit())
            return;

        Cell cell = slice.LoadRef();

        if (!cell.IsExotic)
        {
            CellSlice innerSlice = cell.BeginParse(slice.Context);
            DeserializeRoot(ref innerSlice);
            innerSlice.EndParse();
        }
    }
    protected virtual void DeserializeRoot(ref CellSlice slice)
    {
        HmKey keyInfo = KeyInfo;
        byte[] keyBuilderBuffer = ArrayPool<byte>.Shared.Rent(keyInfo.Bytes);
        CellBuilder keyBuilder = new CellBuilder(keyBuilderBuffer, keyInfo.Bits, Span<Cell>.Empty);

        try
        {
            DeserializeNode(ref slice, ref keyBuilder, ref keyInfo);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(keyBuilderBuffer);
        }
    }
    protected virtual void DeserializeNode(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo)
    {
        int labelLength = HmLabel.DeserializeSlim(ref slice, ref keyBuilder, ref keyInfo);
        int m = keyInfo.Bits - labelLength;

        if (m == 0)
            DeserializeLeaf(ref slice, ref keyBuilder);
        else
            DeserializeFork(ref slice, ref keyBuilder, m);
    }
    protected virtual void DeserializeFork(ref CellSlice slice, ref CellBuilder keyBuilder, int m)
    {
        HmKey keyInfo = new(m - 1);

        DeserializeBranch(ref slice, ref keyBuilder, ref keyInfo, false);
        DeserializeBranch(ref slice, ref keyBuilder, ref keyInfo, true);
    }
    protected virtual void DeserializeBranch(
        ref CellSlice slice,
        ref CellBuilder keyBuilder,
        ref HmKey keyInfo,
        bool bitValue
    )
    {
        Cell cell = slice.LoadRef();

        if (cell.IsExotic)
            return;

        CellSlice innerSlice = cell.BeginParse(slice.Context);

        if (bitValue)
        {
            keyBuilder.StoreBit(true);
            DeserializeNode(ref innerSlice, ref keyBuilder, ref keyInfo);
        }
        else
        {
            byte[] keyBuilderBuffer = ArrayPool<byte>.Shared.Rent(keyBuilder.BytesLength);
            CellBuilder forkKeyBuilder = keyBuilder.Clone(keyBuilderBuffer, Span<Cell>.Empty);

            try
            {
                forkKeyBuilder.StoreBit(false);
                DeserializeNode(ref innerSlice, ref forkKeyBuilder, ref keyInfo);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(keyBuilderBuffer);
            }
        }

        innerSlice.EndParse();
    }
    protected virtual void DeserializeLeaf(ref CellSlice slice, ref CellBuilder keyBuilder)
    {
        CellSlice keySlice = keyBuilder.ToSlice();
        TKey key = keySlice.Load<TKey>();
        keySlice.EndParse();

        Add(key, slice.Load<TValue>());
    }
    public abstract int GetPayloadSize();
    public virtual void Serialize(ref CellBuilder builder) => SerializeRoot(ref builder);
    public Cell ToCell(bool useSourceCell = true)
    {
        CellBuilder builder = Cell.BeginCell();
        Serialize(ref builder);

        return builder.EndCell();
    }
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public virtual void Deserialize(ref CellSlice slice)
    {
        if (IsReadOnly)
            throw new CellSliceException("HashMap already deserialized.", ref slice);

        DeserializeRoot(ref slice);
    }
    public bool Equals(Hm<TKey, TValue>? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return this.SequenceEqual(other);
    }
    public override bool Equals(object? obj) => Equals(obj as Hm<TKey, TValue>);
    public override int GetHashCode() => Count;
    public void Add(TKey key, TValue value) => _values.Add(key, value);
    public bool ContainsKey(TKey key) => _values.ContainsKey(key);
    public bool Remove(TKey key) => _values.Remove(key);
    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value) => _values.TryGetValue(key, out value);
    public void Add(KeyValuePair<TKey, TValue> item) => _values.Add(item.Key, item.Value);
    public void Clear() => _values.Clear();
    public bool Contains(KeyValuePair<TKey, TValue> item) => _values.Contains(item);
    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        => ((ICollection<KeyValuePair<TKey, TValue>>)_values).CopyTo(array, arrayIndex);
    public bool Remove(KeyValuePair<TKey, TValue> item) => _values.Remove(item.Key);
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => _values.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => _values.GetEnumerator();
}