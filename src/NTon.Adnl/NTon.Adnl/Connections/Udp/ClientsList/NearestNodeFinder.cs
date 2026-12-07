namespace NTon.Adnl.Connections.Udp;

public readonly ref struct NearestNodeFinder<TValue, TOutput>(
    SortedList<Hash, TValue> nodes,
    Hash sourceKey,
    NearestNodeFinder<TValue, TOutput>.Selector selector
)
{
    public delegate TOutput? Selector(TValue value);
    public List<TOutput> GetList(int maxCount)
    {
        int count = nodes.Count;
        List<TOutput> result = new(maxCount);

        if (count <= maxCount)
        {
            for (int i = 0; i < count; i++)
            {
                TOutput? value = selector(nodes.GetValueAtIndex(i));

                if (value is not null)
                    result.Add(value);
            }

            return result;
        }

        SortedDictionary<Hash, TOutput> pq = [];

        for (int i = 0; i < count; i++)
        {
            TOutput? value = selector(nodes.GetValueAtIndex(i));

            if (value is not null)
            {
                Hash clientKey = nodes.GetKeyAtIndex(i);
                Hash distance = clientKey ^ sourceKey;

                pq.Add(distance, value);
            }
        }

        foreach (TOutput value in pq.Values)
        {
            if (result.Count == maxCount)
                break;

            result.Add(value);
        }

        return result;
    }
}