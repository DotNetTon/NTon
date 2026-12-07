using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter pertains to bridges for wrapping tokens from Binance Smart Chain network into tokens on the TON network.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-79-81-and-82-inbound-bridges"/>
[TLBSchema("_ JettonBridgeParams = ConfigParam 81")]
public record BNBJettonBridgeParams : TLBSchema, IConfigParam, IDeserializableTLBSchema<BNBJettonBridgeParams>
{
    public static int Key => 81;
    public required JettonBridgeParams Value { get; init; }

    /// <inheritdoc/>
    public BNBJettonBridgeParams() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BNBJettonBridgeParams(ref CellSlice slice) : base(ref slice) => Value = slice.Load<JettonBridgeParams>();
    public override int GetPayloadSize() => Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Value);
    public static BNBJettonBridgeParams Deserialize(ref CellSlice slice) => new(ref slice);
}