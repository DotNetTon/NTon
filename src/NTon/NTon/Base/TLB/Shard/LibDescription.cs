using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Shard;

[TLBSchema("shared_lib_descr$00 lib:^Cell publishers:(Hashmap 256 True) = LibDescr")]
public record LibDescription : TLBSchema, IDeserializableTLBSchema<LibDescription>
{
    internal const byte OpCode = 0b00;

    [JsonPropertyName("lib")]
    public Cell Lib { get; init; } = Cell.Empty;

    [JsonPropertyName("publishers")]
    public HashMap<Hash, Unit> Publishers { get; } = new(Hash.BitsSize);

    /// <inheritdoc/>
    public LibDescription() { }

    /// <inheritdoc/>
    public LibDescription(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(2), ref slice);

        Lib = slice.LoadRef();
        Publishers.Deserialize(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2);
        builder.StoreRef(Lib);
        builder.StoreSchema(Publishers);
    }
    public static LibDescription Deserialize(ref CellSlice slice) => new(ref slice);
}