namespace NTon.Base.TLB.HashMaps;

internal class CellSliceComparer : IComparer<KeySlice>
{
    public static CellSliceComparer Instance { get; } = new();
    public int Compare(KeySlice? x, KeySlice? y)
    {
        if (ReferenceEquals(x, y))
            return 0;

        if (x is null)
            return -1;

        if (y is null)
            return 1;

        return x.Payload.AsSpan().SequenceCompareTo(y.Payload.AsSpan());
    }
}