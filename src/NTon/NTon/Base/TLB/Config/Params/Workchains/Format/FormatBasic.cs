using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("wfmt_basic#1 vm_version:int32 vm_mode:uint64 = WorkchainFormat 1")]
public record FormatBasic : WorkchainFormat
{
    internal const byte OpCode = 0x1;

    [JsonPropertyName("vm_version")]
    public int VmVersion { get; init; }

    [JsonPropertyName("vm_mode")]
    public ulong VmMode { get; init; }

    /// <inheritdoc/>
    public FormatBasic() { }

    /// <inheritdoc/>
    internal FormatBasic(ref CellSlice slice) : base(ref slice)
    {
        VmVersion = slice.LoadInt32();
        VmMode = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 100;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreInt32(VmVersion);
        builder.StoreUInt64(VmMode);
    }
}