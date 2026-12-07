using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.TokenData;

[TLBSchema("chunked_data#_ data:(HashMapE 32 ^(SnakeData ~0)) = ChunkedData")]
public record ChunkedData : TLBSchema, IDeserializableTLBSchema<ChunkedData>
{
    public HashMapE<TLBUInt32, Ref<SnakeData>> Data { get; } = new(TLBUInt32.BitsCount);

    /// <inheritdoc/>
    public ChunkedData() { }

    /// <inheritdoc/>
    public ChunkedData(ref CellSlice slice) : base(ref slice) => Data.Deserialize(ref slice);
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Data);
    public static ChunkedData Deserialize(ref CellSlice slice) => new(ref slice);
}