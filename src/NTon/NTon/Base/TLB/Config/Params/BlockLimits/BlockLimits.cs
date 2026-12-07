using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(BlockLimitsV1), "block_limits")]
[JsonDerivedType(typeof(BlockLimitsV2), "block_limits_v2")]
public abstract record BlockLimits : TLBSchema, IDeserializableTLBSchema<BlockLimits>
{
    /// <summary>
    /// The limits on the block size in bytes.
    /// </summary>
    [JsonPropertyName("bytes")]
    public required ParamLimits Bytes { get; init; }

    /// <summary>
    /// The limits on the amount of gas that a block can consume.
    /// Gas, in the context of blockchain, is an indicator of computational work.
    /// The limits on underload, soft and hard limits work the same as for size in bytes.
    /// </summary>
    [JsonPropertyName("gas")]
    public required ParamLimits Gas { get; init; }

    /// <summary>
    /// The limits on the difference in logical time between the first and last transaction.
    /// Logical time is a concept used in the TON Blockchain for ordering events.
    /// The limits on underload, soft and hard limits work the same as for size in bytes and gas.
    /// </summary>
    [JsonPropertyName("lt_delta")]
    public required ParamLimits LtDelta { get; init; }

    /// <inheritdoc/>
    internal BlockLimits() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal BlockLimits(ref CellSlice slice) : base(ref slice)
    {
        Bytes = new(ref slice);
        Gas = new(ref slice);
        LtDelta = new(ref slice);
    }
    public override int GetPayloadSize()
        => 8 + Bytes.GetPayloadSize() + Gas.GetPayloadSize() + LtDelta.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Bytes);
        builder.StoreSchema(Gas);
        builder.StoreSchema(LtDelta);
    }
    public static BlockLimits Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            BlockLimitsV1.OpCode => new BlockLimitsV1(ref slice),
            BlockLimitsV2.OpCode => new BlockLimitsV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    BlockLimitsV1.OpCode,
                    BlockLimitsV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}