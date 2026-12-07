using NTon.TLB;

namespace NTon.Base.TLB.TokenData;

[TLBSchema("chunks#01 data:ChunkedData = ContentData")]
public record ChunksContent : ChunkedData, IContentData, IDeserializableTLBSchema<ChunksContent>
{
    internal const byte OpCode = 0x01;

    /// <inheritdoc/>
    public ChunksContent() { }

    /// <inheritdoc/>
    public ChunksContent(ref CellSlice slice) : base(ref slice) { }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
    }
    static ChunksContent IDeserializableTLBSchema<ChunksContent>.Deserialize(ref CellSlice slice) => new(ref slice);
}