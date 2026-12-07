using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("_ (HashmapE 96 ProcessedUpto) = ProcessedInfo")]
public class ProcessedInfo : HashMapE<ProcessedUptoKey, ProcessedUpto>, IDeserializableTLBSchema<ProcessedInfo>
{
    private const int KeySize = 96;

    /// <summary>
    /// Represents an empty instance of the <see cref="ProcessedInfo"/> class.
    /// </summary>
    public static ProcessedInfo Empty { get; } = new();

    /// <inheritdoc/>
    public ProcessedInfo() : base(KeySize) { }

    /// <inheritdoc/>
    public ProcessedInfo(int capacity) : base(KeySize, capacity) { }

    /// <inheritdoc/>
    public ProcessedInfo(ICollection<KeyValuePair<ProcessedUptoKey, ProcessedUpto>> values)
        : base(values, KeySize) { }

    /// <inheritdoc/>
    public ProcessedInfo(ref CellSlice slice) : base(ref slice, KeySize) { }
    public new static ProcessedInfo Deserialize(ref CellSlice slice) => new(ref slice);
}