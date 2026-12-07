using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter pertains to bridges for wrapping TON in Binance Smart Chain network.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-71---73-outbound-bridges"/>
[TLBSchema("_ OracleBridgeParams = ConfigParam 72")]
public record BNBBridge : OracleBridgeParams, IConfigParam, IDeserializableTLBSchema<BNBBridge>
{
    public static int Key => 72;

    /// <inheritdoc/>
    public BNBBridge() { }

    /// <inheritdoc/>
    public BNBBridge(ref CellSlice slice) : base(ref slice) { }
    public new static BNBBridge Deserialize(ref CellSlice slice) => new(ref slice);
}