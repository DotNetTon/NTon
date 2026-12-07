using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Messages;

[TLBSchema("_ (HashmapE 256 SimpleLib) = StateInitLibraries")] // not real schema
public class StateInitLibraries :
    HashMapE<Hash, SimpleLib>,
    IDeserializableTLBSchema<StateInitLibraries>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="StateInitLibraries"/> class.
    /// </summary>
    public static StateInitLibraries Empty { get; } = new();

    /// <inheritdoc/>
    public StateInitLibraries() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public StateInitLibraries(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public StateInitLibraries(ICollection<KeyValuePair<Hash, SimpleLib>> values)
        : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public StateInitLibraries(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static StateInitLibraries Deserialize(ref CellSlice slice)
    {
        if (slice.LoadBit())
        {
            Cell cell = slice.LoadRef();

            if (!cell.IsExotic)
            {
                StateInitLibraries hashMap = new();
                CellSlice innerSlice = cell.BeginParse(slice.Context);

                hashMap.DeserializeRoot(ref innerSlice);
                innerSlice.EndParse();

                return hashMap;
            }
        }

        return Empty;
    }
}