using NTon.Base.TLB.Crypto;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("_ (HashmapE 16 CryptoSignaturePair) = BlockSignaturesList")] // not real schema
public class BlockSignaturesList :
    HashMapE<TLBUInt16, CryptoSignaturePair>,
    IDeserializableTLBSchema<BlockSignaturesList>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="BlockSignaturesList"/> class.
    /// </summary>
    public static BlockSignaturesList Empty { get; } = new();

    /// <inheritdoc/>
    public BlockSignaturesList() : base(TLBUInt16.BitsCount) { }

    /// <inheritdoc/>
    public BlockSignaturesList(int capacity) : base(TLBUInt16.BitsCount, capacity) { }

    /// <inheritdoc/>
    public BlockSignaturesList(ICollection<KeyValuePair<TLBUInt16, CryptoSignaturePair>> values)
        : base(values, TLBUInt16.BitsCount) { }

    /// <inheritdoc/>
    public BlockSignaturesList(ref CellSlice slice) : base(ref slice, TLBUInt16.BitsCount) { }
    public new static BlockSignaturesList Deserialize(ref CellSlice slice) => new(ref slice);
}