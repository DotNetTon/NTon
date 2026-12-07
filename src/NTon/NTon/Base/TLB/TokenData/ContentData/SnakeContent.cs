using System.Text;
using NTon.TLB;

namespace NTon.Base.TLB.TokenData;

[TLBSchema("snake#00 data:(SnakeData ~n) = ContentData")]
public record SnakeContent : SnakeData, IContentData, IDeserializableTLBSchema<SnakeContent>
{
    internal const byte OpCode = 0x00;

    /// <inheritdoc/>
    public SnakeContent() { }

    /// <inheritdoc/>
    public SnakeContent(string text, Encoding? encoding = null) : base(text, encoding) { }

    /// <inheritdoc/>
    public SnakeContent(ref CellSlice slice) : base(ref slice) { }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
    }
    static SnakeContent IDeserializableTLBSchema<SnakeContent>.Deserialize(ref CellSlice slice) => new(ref slice);
}