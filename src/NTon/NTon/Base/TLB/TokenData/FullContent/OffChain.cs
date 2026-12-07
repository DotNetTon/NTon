using NTon.TLB;

namespace NTon.Base.TLB.TokenData;

[TLBSchema("text#_ {n:#} data:(SnakeData ~n) = Text")]
[TLBSchema("offchain#01 uri:Text = FullContent")]
public record OffChain : TLBSchema, IFullContent
{
    internal const byte OpCode = 0x01;
    public string Uri { get; init; } = string.Empty;

    /// <inheritdoc/>
    public OffChain() { }

    /// <inheritdoc/>
    internal OffChain(ref CellSlice slice) : base(ref slice) => Uri = SnakeData.Load(ref slice);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        SnakeData.Store(ref builder, Uri);
    }
}