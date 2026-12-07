using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter pertains to bridges for wrapping TON in Ethereum network.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-71---73-outbound-bridges"/>
[TLBSchema("_ OracleBridgeParams = ConfigParam 71")]
public record ETHBridge : OracleBridgeParams, IConfigParam, IDeserializableTLBSchema<ETHBridge>
{
    public static int Key => 71;

    /// <inheritdoc/>
    public ETHBridge() { }

    /// <inheritdoc/>
    public ETHBridge(ref CellSlice slice) : base(ref slice) { }
    public new static ETHBridge Deserialize(ref CellSlice slice) => new(ref slice);
}