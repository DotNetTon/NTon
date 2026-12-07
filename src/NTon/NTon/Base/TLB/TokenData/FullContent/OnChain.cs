using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.TokenData;

[TLBSchema("onchain#00 data:(HashMapE 256 ^ContentData) = FullContent")]
public record OnChain : TLBSchema, IFullContent
{
    internal const byte OpCode = 0x00;
    public required HashMap Data { get; init; }

    /// <inheritdoc/>
    public OnChain() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal OnChain(ref CellSlice slice) : base(ref slice) => Data = new(ref slice);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Data);
    }
    public class HashMap : HashMapE<Hash, Ref<IContentData>>, IDeserializableTLBSchema<HashMap>
    {
        /// <inheritdoc/>
        public HashMap() : base(Hash.BitsSize) { }

        /// <inheritdoc/>
        public HashMap(int capacity) : base(Hash.BitsSize, capacity) { }

        /// <inheritdoc/>
        public HashMap(ICollection<KeyValuePair<Hash, Ref<IContentData>>> values) : base(values, Hash.BitsSize) { }

        /// <inheritdoc/>
        public HashMap(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
        static HashMap IDeserializableTLBSchema<HashMap>.Deserialize(ref CellSlice slice) => new(ref slice);
    }
}