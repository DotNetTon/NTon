using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("jetton_bridge_params_v0#00 " +
    "bridge_address:bits256 " +
    "oracles_address:bits256 " +
    "oracles:(HashmapE 256 uint256) " +
    "state_flags:uint8 " +
    "burn_bridge_fee:Coins " +
    "= JettonBridgeParams"
)]
public record JettonBridgeParamsV0 : JettonBridgeParams
{
    internal const byte OpCode = 0x00;

    [JsonPropertyName("burn_bridge_fee")]
    public Coins BurnBridgeFee { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public JettonBridgeParamsV0() { }

    /// <inheritdoc/>
    internal JettonBridgeParamsV0(ref CellSlice slice) : base(ref slice) => BurnBridgeFee = new(ref slice);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreSchema(BurnBridgeFee);
    }
}