using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("size_limits_config#01 " +
    "max_msg_bits:uint32 " +
    "max_msg_cells:uint32 " +
    "max_library_cells:uint32 " +
    "max_vm_data_depth:uint16 " +
    "max_ext_msg_size:uint32 " +
    "max_ext_msg_depth:uint16 " +
    "= SizeLimitsConfig"
)]
public record SizeLimitsConfigV1 : SizeLimitsConfig
{
    internal const byte OpCode = 0x01;

    /// <inheritdoc/>
    public SizeLimitsConfigV1() { }

    /// <inheritdoc/>
    internal SizeLimitsConfigV1(ref CellSlice slice) : base(ref slice) { }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
    }
}