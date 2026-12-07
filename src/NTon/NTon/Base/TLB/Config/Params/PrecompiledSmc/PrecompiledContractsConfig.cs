using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("precompiled_contracts_config#c0 list:(HashmapE 256 PrecompiledSmc) = PrecompiledContractsConfig")]
public record PrecompiledContractsConfig : TLBSchema, IDeserializableTLBSchema<PrecompiledContractsConfig>
{
    internal const byte OpCode = 0xC0;

    [JsonPropertyName("list")]
    public HashMapE<Hash, PrecompiledSmc> List { get; } = new(Hash.BitsSize);

    /// <inheritdoc/>
    public PrecompiledContractsConfig() { }

    /// <inheritdoc/>
    public PrecompiledContractsConfig(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        List.Deserialize(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(List);
    }
    public static PrecompiledContractsConfig Deserialize(ref CellSlice slice) => new(ref slice);
}