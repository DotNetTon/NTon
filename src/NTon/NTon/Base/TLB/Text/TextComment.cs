using System.Text;
using NTon.TLB;

namespace NTon.Base.TLB.Text;

/// <seealso href="https://docs.ton.org/develop/smart-contracts/guidelines/internal-messages#simple-message-with-comment"/>
[TLBSchema(0x00000000, "TextComment")]
public record TextComment : OpCodeTLBSchema<TextComment>, IDeserializableTLBSchema<TextComment>
{
    public Encoding Encoding { get; init; } = SnakeData.DefaultEncoding;
    public string Text { get; init; } = string.Empty;

    /// <inheritdoc/>
    public TextComment() { }

    /// <inheritdoc/>
    public TextComment(string text, Encoding? encoding = null)
    {
        Text = text;

        if (encoding is not null)
            Encoding = encoding;
    }

    /// <inheritdoc/>
    public TextComment(ref CellSlice slice) : base(ref slice) => Text = SnakeData.Load(ref slice, Encoding);
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        SnakeData.Store(ref builder, Text, Encoding);
    }
    public static TextComment Deserialize(ref CellSlice slice) => new(ref slice);
}