namespace NTon.Base.TLB.HashMaps;

public readonly ref struct HmDictionarySlice<TValue>
{
    public int Count => Keys.Length;
    public ReadOnlySpan<KeySlice> Keys { get; }
    public ReadOnlySpan<TValue> Values { get; }
    public KeyValuePair<KeySlice, TValue> this[int index] => new(Keys[index], Values[index]);
    public HmDictionarySlice(HmDictionary<TValue> hm)
    {
        Keys = hm.Keys;
        Values = hm.Values;
    }
    private HmDictionarySlice(HmDictionarySlice<TValue> hm, int startIndex, int count)
    {
        Keys = hm.Keys.Slice(startIndex, count);
        Values = hm.Values.Slice(startIndex, count);
    }
    public void SliceByKeyBit(out HmDictionarySlice<TValue> left, out HmDictionarySlice<TValue> right)
    {
        bool sliced = false;
        int index = 0;
        int count = Count;
        ReadOnlySpan<KeySlice> keys = Keys;

        for (int i = 0; i < count; i++)
        {
            KeySlice key = keys[i];

            if (!key.LoadBit() || sliced)
                continue;

            sliced = true;
            index = i;
        }

        left = new(this, 0, index);
        right = new(this, index, count - index);
    }
}