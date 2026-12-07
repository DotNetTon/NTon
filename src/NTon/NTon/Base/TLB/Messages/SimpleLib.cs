using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Messages;

[TLBSchema("simple_lib$_ public:Bool root:^Cell = SimpleLib")]
public record SimpleLib : TLBSchema, IDeserializableTLBSchema<SimpleLib>
{
    [JsonPropertyName("public")]
    public bool Public { get; init; }

    [JsonPropertyName("root")]
    public Cell Root { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public SimpleLib() { }

    /// <inheritdoc/>
    public SimpleLib(ref CellSlice slice) : base(ref slice)
    {
        Public = slice.LoadBit();
        Root = slice.LoadRef();
    }
    public override int GetPayloadSize() => 1;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(Public);
        builder.StoreRef(Root);
    }
    public static SimpleLib Deserialize(ref CellSlice slice) => new(ref slice);
}