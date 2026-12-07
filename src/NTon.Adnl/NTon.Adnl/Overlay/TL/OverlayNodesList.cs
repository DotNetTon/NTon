using System.Collections;

namespace NTon.Adnl.Overlay.TL;

public class OverlayNodesList<T>(int capacity) : IReadOnlyList<T>
    where T : IOverlayNode
{
    public int Count => _nodes.Count;
    public int Capacity { get; } = capacity;
    public T this[int index] => _nodes[index];

    private readonly List<T> _nodes = new(capacity);
    public void Add(T node)
    {
        int oldestIndex = -1;
        int oldestVersion = int.MaxValue;

        for (int i = 0; i < Count; i++)
        {
            T existNode = _nodes[i];

            if (existNode.Id.Equals(node.Id))
            {
                if (node.Version > existNode.Version)
                    _nodes[i] = node;

                return;
            }

            if (existNode.Version < oldestVersion)
            {
                oldestVersion = existNode.Version;
                oldestIndex = i;
            }
        }

        if (Count >= Capacity)
        {
            if (node.Version > oldestVersion)
                _nodes[oldestIndex] = node;
        }
        else
        {
            _nodes.Add(node);
        }
    }
    public bool UnorderedEquals(IReadOnlyList<T> other)
    {
        if (_nodes.Count != other.Count)
            return false;

        for (int i = 0; i < Count; i++)
        {
            if (!other.Contains(this[i]))
                return false;
        }

        return true;
    }
    public IEnumerator<T> GetEnumerator() => _nodes.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}