using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("precompiled_smc#b0 gas_usage:uint64 = PrecompiledSmc")]
public record PrecompiledSmc : TLBSchema, IDeserializableTLBSchema<PrecompiledSmc>
{
    internal const byte OpCode = 0xB0;

    [JsonPropertyName("gas_usage")]
    public ulong GasUsage { get; init; }

    /// <inheritdoc/>
    public PrecompiledSmc() { }

    /// <inheritdoc/>
    public PrecompiledSmc(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        GasUsage = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 72;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt64(GasUsage);
    }
    public static PrecompiledSmc Deserialize(ref CellSlice slice) => new(ref slice);
}