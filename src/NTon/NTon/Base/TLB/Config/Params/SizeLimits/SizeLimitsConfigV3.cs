using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("size_limits_config_v3#03 " +
    "max_msg_bits:uint32 " +
    "max_msg_cells:uint32 " +
    "max_library_cells:uint32 " +
    "max_vm_data_depth:uint16 " +
    "max_ext_msg_size:uint32 " +
    "max_ext_msg_depth:uint16 " +
    "max_acc_state_cells:uint32 " +
    "max_mc_acc_state_cells:uint32 " +
    "max_acc_public_libraries:uint32 " +
    "defer_out_queue_size_limit:uint32 " +
    "max_msg_extra_currencies:uint32 " +
    "max_acc_fixed_prefix_length:uint8 " +
    "acc_state_cells_for_storage_dict:uint32 " +
    "max_transaction_library_loads:(Maybe uint32) " +
    "max_total_msg_bits:uint32 " +
    "max_total_msg_cells:uint32 " +
    "out_msg_queue_size_hard_limit:uint32 " +
    "out_msg_queue_size_soft_limit:uint32 " +
    "= SizeLimitsConfig"
)]
public record SizeLimitsConfigV3 : SizeLimitsConfig
{
    internal const byte OpCode = 0x02;

    /// <summary>
    /// Maximum number of cells that an account state can occupy.
    /// </summary>
    [JsonPropertyName("max_acc_state_cells")]
    public uint MaxAccStateCells { get; init; } = 1 << 16;

    /// <summary>
    /// Maximum number of cells that an account state can occupy in masterchain.
    /// </summary>
    [JsonPropertyName("max_mc_acc_state_cells")]
    public uint MaxMcAccStateCells { get; init; } = 1 << 11;

    [JsonPropertyName("max_acc_public_libraries")]
    public uint MaxAccPublicLibraries { get; init; } = 256;

    [JsonPropertyName("defer_out_queue_size_limit")]
    public uint DeferOutQueueSizeLimit { get; init; } = 256;

    [JsonPropertyName("max_msg_extra_currencies")]
    public uint MaxMsgExtraCurrencies { get; init; } = 2;

    [JsonPropertyName("max_acc_fixed_prefix_length")]
    public byte MaxAccFixedPrefixLength { get; init; } = 8;

    [JsonPropertyName("acc_state_cells_for_storage_dict")]
    public uint AccStateCellsForStorageDict { get; init; } = 26;

    [JsonPropertyName("max_transaction_library_loads")]
    public uint? MaxTransactionLibraryLoads { get; init; } = uint.MaxValue;

    [JsonPropertyName("max_total_msg_bits")]
    public uint MaxTotalMsgBits { get; init; }

    [JsonPropertyName("max_total_msg_cells")]
    public uint MaxTotalMsgCells { get; init; }

    [JsonPropertyName("out_msg_queue_size_hard_limit")]
    public uint OutMsgQueueSizeHardLimit { get; init; }

    [JsonPropertyName("out_msg_queue_size_soft_limit")]
    public uint OutMsgQueueSizeSoftLimit { get; init; }

    private static readonly TLBDeserializer<uint> LoadDelegate = (ref x) => x.LoadUInt32();
    private static readonly TLBSerializer<uint> StoreDelegate = (ref x, value) => x.StoreUInt32(value);

    /// <inheritdoc/>
    public SizeLimitsConfigV3() { }

    /// <inheritdoc/>
    internal SizeLimitsConfigV3(ref CellSlice slice) : base(ref slice)
    {
        MaxAccStateCells = slice.LoadUInt32();
        MaxMcAccStateCells = slice.LoadUInt32();
        MaxAccPublicLibraries = slice.LoadUInt32();
        DeferOutQueueSizeLimit = slice.LoadUInt32();
        MaxMsgExtraCurrencies = slice.LoadUInt32();
        MaxAccFixedPrefixLength = slice.LoadUInt8();
        AccStateCellsForStorageDict = slice.LoadUInt32();
        MaxTransactionLibraryLoads = slice.LoadMaybeValue(LoadDelegate);
        MaxTotalMsgBits = slice.LoadUInt32();
        MaxTotalMsgCells = slice.LoadUInt32();
        OutMsgQueueSizeHardLimit = slice.LoadUInt32();
        OutMsgQueueSizeSoftLimit = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => base.GetPayloadSize() + 297;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreUInt32(MaxAccStateCells);
        builder.StoreUInt32(MaxMcAccStateCells);
        builder.StoreUInt32(MaxAccPublicLibraries);
        builder.StoreUInt32(DeferOutQueueSizeLimit);
        builder.StoreUInt32(MaxMsgExtraCurrencies);
        builder.StoreUInt8(MaxAccFixedPrefixLength);
        builder.StoreUInt32(AccStateCellsForStorageDict);
        builder.StoreMaybeValue(MaxTransactionLibraryLoads, StoreDelegate);
        builder.StoreUInt32(MaxTotalMsgBits);
        builder.StoreUInt32(MaxTotalMsgCells);
        builder.StoreUInt32(OutMsgQueueSizeHardLimit);
        builder.StoreUInt32(OutMsgQueueSizeSoftLimit);
    }
}