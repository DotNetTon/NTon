using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(SizeLimitsConfigV1), "size_limits_config")]
[JsonDerivedType(typeof(SizeLimitsConfigV2), "size_limits_config_v2")]
[JsonDerivedType(typeof(SizeLimitsConfigV3), "size_limits_config_v3")]
public abstract record SizeLimitsConfig : TLBSchema, IDeserializableTLBSchema<SizeLimitsConfig>
{
    /// <summary>
    /// Maximum message size in bits.
    /// </summary>
    [JsonPropertyName("max_msg_bits")]
    public uint MaxMsgBits { get; init; } = 1 << 21;

    /// <summary>
    /// Maximum number of cells (a form of storage unit) a message can occupy.
    /// </summary>
    [JsonPropertyName("max_msg_cells")]
    public uint MaxMsgCells { get; init; } = 1 << 13;

    /// <summary>
    /// Maximum number of cells that can be used for library cells.
    /// </summary>
    [JsonPropertyName("max_library_cells")]
    public uint MaxLibraryCells { get; init; } = 1000;

    /// <summary>
    /// Maximum cell depth in messages and account state.
    /// </summary>
    [JsonPropertyName("max_vm_data_depth")]
    public ushort MaxVmDataDepth { get; init; } = 512;

    /// <summary>
    /// Maximum external message size in bits.
    /// </summary>
    [JsonPropertyName("max_ext_msg_size")]
    public uint MaxExtMsgSize { get; init; } = 65535;

    /// <summary>
    /// Maximum external message depth.
    /// This could refer to the depth of the data structure within the message.
    /// </summary>
    [JsonPropertyName("max_ext_msg_depth")]
    public ushort MaxExtMsgDepth { get; init; } = 512;

    /// <inheritdoc/>
    internal SizeLimitsConfig() { }

    /// <inheritdoc/>
    internal SizeLimitsConfig(ref CellSlice slice) : base(ref slice)
    {
        MaxMsgBits = slice.LoadUInt32();
        MaxMsgCells = slice.LoadUInt32();
        MaxLibraryCells = slice.LoadUInt32();
        MaxVmDataDepth = slice.LoadUInt16();
        MaxExtMsgSize = slice.LoadUInt32();
        MaxExtMsgDepth = slice.LoadUInt16();
    }
    public override int GetPayloadSize() => 168;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(MaxMsgBits);
        builder.StoreUInt32(MaxMsgCells);
        builder.StoreUInt32(MaxLibraryCells);
        builder.StoreUInt16(MaxVmDataDepth);
        builder.StoreUInt32(MaxExtMsgSize);
        builder.StoreUInt16(MaxExtMsgDepth);
    }
    public static SizeLimitsConfig Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            SizeLimitsConfigV1.OpCode => new SizeLimitsConfigV1(ref slice),
            SizeLimitsConfigV2.OpCode => new SizeLimitsConfigV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    SizeLimitsConfigV1.OpCode,
                    SizeLimitsConfigV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}