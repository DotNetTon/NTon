using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Blocks;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(BlockCreateStatsDef), "block_create_stats")]
[JsonDerivedType(typeof(BlockCreateStatsExt), "block_create_stats_ext")]
public abstract record BlockCreateStats : TLBSchema, IDeserializableTLBSchema<BlockCreateStats>
{
    /// <inheritdoc/>
    internal BlockCreateStats() { }

    /// <inheritdoc/>
    internal BlockCreateStats(ref CellSlice slice) : base(ref slice) { }
    public static BlockCreateStats Deserialize(ref CellSlice slice)
    {
        byte schema = slice.LoadUInt8();

        return schema switch
        {
            BlockCreateStatsDef.OpCode => new BlockCreateStatsDef(ref slice),
            BlockCreateStatsExt.OpCode => new BlockCreateStatsExt(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    BlockCreateStatsDef.OpCode,
                    BlockCreateStatsExt.OpCode
                ],
                schema,
                ref slice
            )
        };
    }
}