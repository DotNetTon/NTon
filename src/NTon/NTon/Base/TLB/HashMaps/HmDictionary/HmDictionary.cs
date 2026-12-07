namespace NTon.Base.TLB.HashMaps;

public class HmDictionary<TValue>(int capacity)
{
    private const int DefaultCapacity = 4;
    public int Count { get; private set; }
    public int Capacity => _keys.Length;
    public ReadOnlySpan<KeySlice> Keys => _keys.AsSpan(0, Count);
    public ReadOnlySpan<TValue> Values => _values.AsSpan(0, Count);

    private KeySlice[] _keys = new KeySlice[capacity];
    private TValue[] _values = new TValue[capacity];
    public HmDictionary() : this(0) { }
    public void Add(KeyValuePair<KeySlice, TValue> item) => Add(item.Key, item.Value);
    public void Add(KeySlice key, TValue value)
    {
        int size = Count;
        Count = size + 1;

        if (size >= Capacity)
        {
            int capacity = GetNewCapacity(Count);

            Array.Resize(ref _keys, capacity);
            Array.Resize(ref _values, capacity);
        }

        _keys[size] = key;
        _values[size] = value;
    }
    public void Sort()
    {
        _keys.AsSpan(0, Count).Sort(
            _values.AsSpan(0, Count),
            CellSliceComparer.Instance
        );
    }
    public void Clear()
    {
        Array.Clear(_keys);
        Array.Clear(_values);
        Count = 0;
    }
    private int GetNewCapacity(int capacity)
    {
        int newCapacity = _keys.Length == 0 ? DefaultCapacity : 2 * _keys.Length;

        if (newCapacity > Array.MaxLength)
            newCapacity = Array.MaxLength;

        if (newCapacity < capacity)
            newCapacity = capacity;

        return newCapacity;
    }
}