using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("workchain#a6 " +
    "enabled_since:uint32 " +
    "monitor_min_split:(## 8) " +
    "min_split:(## 8) " +
    "max_split:(## 8) { monitor_min_split <= min_split } { min_split <= max_split } { max_split <= 60 } " +
    "basic:(## 1) " +
    "active:Bool " +
    "accept_msgs:Bool " +
    "flags:(## 13) { flags = 0 } " +
    "zerostate_root_hash:bits256 " +
    "zerostate_file_hash:bits256 " +
    "version:uint32 " +
    "format:(WorkchainFormat basic) " +
    "= WorkchainDescr"
)]
public record WorkchainV1 : WorkchainDescription
{
    internal const byte OpCode = 0xA6;

    /// <inheritdoc/>
    public WorkchainV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal WorkchainV1(ref CellSlice slice) : base(ref slice) { }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
    }
}