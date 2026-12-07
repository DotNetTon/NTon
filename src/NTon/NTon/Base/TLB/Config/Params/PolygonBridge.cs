using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter pertains to bridges for wrapping TON in Polygon network.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-71---73-outbound-bridges"/>
[TLBSchema("_ OracleBridgeParams = ConfigParam 73")]
public record PolygonBridge : OracleBridgeParams, IConfigParam, IDeserializableTLBSchema<PolygonBridge>
{
    public static int Key => 73;

    /// <inheritdoc/>
    public PolygonBridge() { }

    /// <inheritdoc/>
    public PolygonBridge(ref CellSlice slice) : base(ref slice) { }
    public new static PolygonBridge Deserialize(ref CellSlice slice) => new(ref slice);
}