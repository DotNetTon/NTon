using System.Runtime.CompilerServices;
using NTon.TLB.Cells.Bag;

namespace NTon.TLB.Cells;

/// <summary>
/// Represents container for a <see cref="Cell"/> hashes.
/// </summary>
internal readonly struct CellHashes : IEquatable<CellHashes>
{
    /// <summary>
    /// The number of bytes required to store a hash entry.
    /// </summary>
    /// <remarks><see cref="Hash.BytesSize"/> + <see cref="Cell.DepthSize"/>.</remarks>
    public const int EntrySize = Hash.BytesSize + Cell.DepthSize;

    /// <summary>
    /// The maximum number of entries.
    /// </summary>
    /// <remarks>The value of the <see cref="LevelMask.HashesCount"/> for the maximum level mask.</remarks>
    public const int MaxEntries = 3;

    /// <summary>
    /// Indicates that the hashes have been calculated, or that this is an empty structure.
    /// </summary>
    public bool Calculated { get; }

    /// <summary>
    /// The number of entries.
    /// </summary>
    public int Count { get; }

    private readonly InlineArray3<Hash> _hashes;
    private readonly InlineArray3<short> _depths;
    private readonly int _hashCode;
    public CellHashes(InlineArray3<Hash> hashes, InlineArray3<short> depths, int count)
    {
        if (count is < 1 or > MaxEntries)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                count,
                $"Must be between 1 and {MaxEntries}."
            );
        }

        HashCode hc = new();

        for (int i = 0; i < count; i++)
            hc.Add(hashes[i]);

        for (int i = 0; i < count; i++)
            hc.Add(depths[i]);

        Calculated = true;
        Count = count;
        _hashes = hashes;
        _depths = depths;
        _hashCode = hc.ToHashCode();
    }
    public CellHashes(ref BoCReader reader, LevelMask levelMask)
    {
        int count = levelMask.HashesCount;
        HashCode hc = new();

        for (int i = 0; i < count; i++)
        {
            Hash hash = _hashes[i] = new(reader.ReadBytes(Hash.BytesSize));
            hc.Add(hash);
        }

        for (int i = 0; i < count; i++)
        {
            short depth = _depths[i] = reader.ReadInt16();
            hc.Add(depth);
        }

        Calculated = true;
        Count = count;
        _hashCode = hc.ToHashCode();
    }
    public Hash GetHash(int index)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, (uint)Count, nameof(index));

        return _hashes[index];
    }
    public short GetDepth(int index)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, (uint)Count, nameof(index));

        return _depths[index];
    }
    public void Serialize(ref BoCWriter writer)
    {
        int count = Count;

        for (int i = 0; i < count; i++)
            writer.Write(_hashes[i].AsSpan());

        for (int i = 0; i < count; i++)
            writer.Write(_depths[i]);
    }
    public override int GetHashCode() => _hashCode;
    public override bool Equals(object? obj) => obj is CellHashes other && Equals(other);
    public bool Equals(CellHashes other)
    {
        int count = Count;

        if (count != other.Count)
            return false;

        for (int i = 0; i < count; i++)
        {
            if (_depths[i] != other._depths[i])
                return false;
        }

        for (int i = 0; i < count; i++)
        {
            // hash can be null
            if (!Equals(_hashes[i], other._hashes[i]))
                return false;
        }

        return true;
    }
}