using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace NTon.TLB.Cells;

public readonly struct CellRefs : IEquatable<CellRefs>
{
    public int Count { get; }
    public ReadOnlySpan<Cell> Span => Count > 0
        ? MemoryMarshal.CreateReadOnlySpan(ref GetPtr(), Count)
        : ReadOnlySpan<Cell>.Empty;
    public Cell this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, (uint)Count, nameof(index));

            return _items[index];
        }
    }
    public CellRefs(ReadOnlySpan<Cell> items)
    {
        if (items.Length > Cell.MaxRefs)
        {
            throw new ArgumentException(
                nameof(items),
                $"The length must be between 0 and {Cell.MaxRefs}."
            );
        }

        Count = items.Length;
        items.CopyTo(_items);
    }
    internal CellRefs(InlineArray4<Cell> items, int refsCount)
    {
        if (refsCount is < 0 or > Cell.MaxRefs)
        {
            throw new ArgumentOutOfRangeException(
                nameof(refsCount),
                refsCount,
                $"Must be between 0 and {Cell.MaxRefs}."
            );
        }

        Count = refsCount;
        _items = items;
    }
    private readonly InlineArray4<Cell> _items;
    internal Span<Cell> GetSpan() => MemoryMarshal.CreateSpan(ref GetPtr(), Count);
    private ref Cell GetPtr() => ref Unsafe.As<InlineArray4<Cell>, Cell>(ref Unsafe.AsRef(in _items));
    public bool Equals(CellRefs other) => Span.SequenceEqual(other.Span);
    public override bool Equals(object? obj) => obj is CellRefs other && Equals(other);
    public override int GetHashCode() => Count;
    public static bool operator ==(CellRefs a, CellRefs b) => a.Equals(b);
    public static bool operator !=(CellRefs a, CellRefs b) => !a.Equals(b);
}