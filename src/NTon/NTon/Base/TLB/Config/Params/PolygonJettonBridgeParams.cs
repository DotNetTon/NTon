using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter pertains to bridges for wrapping tokens from Polygon network into tokens on the TON network.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-79-81-and-82-inbound-bridges"/>
[TLBSchema("_ JettonBridgeParams = ConfigParam 82")]
public record PolygonJettonBridgeParams :
    TLBSchema,
    IConfigParam,
    IDeserializableTLBSchema<PolygonJettonBridgeParams>
{
    public static int Key => 82;
    public required JettonBridgeParams Value { get; init; }

    /// <inheritdoc/>
    public PolygonJettonBridgeParams() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PolygonJettonBridgeParams(ref CellSlice slice) : base(ref slice) => Value = slice.Load<JettonBridgeParams>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static PolygonJettonBridgeParams Deserialize(ref CellSlice slice) => new(ref slice);
}