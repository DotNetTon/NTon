using NTon.Base.TLB.HashMaps;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TLB.Cells;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Base.TLB.Transactions;

[TLBSchema("_ (HashmapE 15 ^(Message Any)) = OutMessages")] // not real schema
public class OutMessages : HashMapE<TLBUInt16, Ref<Message>>, IDeserializableTLBSchema<OutMessages>
{
    private const int KeySize = 15;

    /// <summary>
    /// Represents an empty instance of the <see cref="OutMessages"/> class.
    /// </summary>
    public static OutMessages Empty { get; } = new();

    /// <inheritdoc/>
    public OutMessages() : base(KeySize) { }

    /// <inheritdoc/>
    public OutMessages(int capacity) : base(KeySize, capacity) { }

    /// <inheritdoc/>
    public OutMessages(ICollection<KeyValuePair<TLBUInt16, Ref<Message>>> values) : base(values, KeySize) { }

    /// <inheritdoc/>
    public OutMessages(ref CellSlice slice) : base(ref slice, KeySize) { }
    public new static OutMessages Deserialize(ref CellSlice slice)
    {
        if (slice.LoadBit())
        {
            Cell cell = slice.LoadRef();

            if (!cell.IsExotic)
            {
                OutMessages hashMap = new();
                CellSlice innerSlice = cell.BeginParse(slice.Context);

                hashMap.DeserializeRoot(ref innerSlice);
                innerSlice.EndParse();

                return hashMap;
            }
        }

        return Empty;
    }
}