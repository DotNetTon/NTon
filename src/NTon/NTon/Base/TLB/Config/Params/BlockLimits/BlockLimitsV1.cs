using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("block_limits#5d " +
    "bytes:ParamLimits " +
    "gas:ParamLimits " +
    "lt_delta:ParamLimits " +
    "= BlockLimits"
)]
public record BlockLimitsV1 : BlockLimits
{
    internal const byte OpCode = 0x5D;

    /// <inheritdoc/>
    public BlockLimitsV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal BlockLimitsV1(ref CellSlice slice) : base(ref slice) { }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
    }
}