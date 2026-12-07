using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("jetton_bridge_params_v1#01 " +
    "bridge_address:bits256 " +
    "oracles_address:bits256 " +
    "oracles:(HashmapE 256 uint256) " +
    "state_flags:uint8 " +
    "prices:^JettonBridgePrices " +
    "external_chain_address:bits256 " +
    "= JettonBridgeParams"
)]
public record JettonBridgeParamsV1 : JettonBridgeParams
{
    internal const byte OpCode = 0x01;

    [JsonPropertyName("prices")]
    public required JettonBridgePrices Prices { get; init; }

    /// <summary>
    /// The bridge contract address in another blockchain.
    /// </summary>
    [JsonPropertyName("external_chain_address")]
    public Hash ExternalChainAddress { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public JettonBridgeParamsV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal JettonBridgeParamsV1(ref CellSlice slice) : base(ref slice)
    {
        Prices = slice.LoadRef<JettonBridgePrices>();
        ExternalChainAddress = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreRefSchema(Prices);
        builder.StoreSchema(ExternalChainAddress);
    }
}