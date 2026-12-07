using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// The list of <see href="https://docs.ton.org/foundations/precompiled">precompiled contracts</see> is stored in the masterchain config.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-45-precompiled-contracts"/>
[TLBSchema("_ PrecompiledContractsConfig = ConfigParam 45")]
public record PrecompiledContracts :
    PrecompiledContractsConfig,
    IConfigParam,
    IDeserializableTLBSchema<PrecompiledContracts>
{
    public static int Key => 45;

    /// <inheritdoc/>
    public PrecompiledContracts() { }

    /// <inheritdoc/>
    public PrecompiledContracts(ref CellSlice slice) : base(ref slice) { }
    static PrecompiledContracts IDeserializableTLBSchema<PrecompiledContracts>.Deserialize(ref CellSlice slice)
        => new(ref slice);
}