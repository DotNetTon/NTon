using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("jetton_bridge_prices#_ " +
    "bridge_burn_fee:Coins " +
    "bridge_mint_fee:Coins " +
    "wallet_min_tons_for_storage:Coins " +
    "wallet_gas_consumption:Coins " +
    "minter_min_tons_for_storage:Coins " +
    "discover_gas_consumption:Coins " +
    "= JettonBridgePrices"
)]
public record JettonBridgePrices : TLBSchema, IDeserializableTLBSchema<JettonBridgePrices>
{
    [JsonPropertyName("bridge_burn_fee")]
    public Coins BridgeBurnFee { get; init; } = Coins.Zero;

    [JsonPropertyName("bridge_mint_fee")]
    public Coins BridgeMintFee { get; init; } = Coins.Zero;

    [JsonPropertyName("wallet_min_tons_for_storage")]
    public Coins WalletMinTonsForStorage { get; init; } = Coins.Zero;

    [JsonPropertyName("wallet_gas_consumption")]
    public Coins WalletGasConsumption { get; init; } = Coins.Zero;

    [JsonPropertyName("minter_min_tons_for_storage")]
    public Coins MinterMinTonsForStorage { get; init; } = Coins.Zero;

    [JsonPropertyName("discover_gas_consumption")]
    public Coins DiscoverGasConsumption { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public JettonBridgePrices() { }

    /// <inheritdoc/>
    public JettonBridgePrices(ref CellSlice slice) : base(ref slice)
    {
        BridgeBurnFee = new(ref slice);
        BridgeMintFee = new(ref slice);
        WalletMinTonsForStorage = new(ref slice);
        WalletGasConsumption = new(ref slice);
        MinterMinTonsForStorage = new(ref slice);
        DiscoverGasConsumption = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(BridgeBurnFee);
        builder.StoreSchema(BridgeMintFee);
        builder.StoreSchema(WalletMinTonsForStorage);
        builder.StoreSchema(WalletGasConsumption);
        builder.StoreSchema(MinterMinTonsForStorage);
        builder.StoreSchema(DiscoverGasConsumption);
    }
    public static JettonBridgePrices Deserialize(ref CellSlice slice) => new(ref slice);
}