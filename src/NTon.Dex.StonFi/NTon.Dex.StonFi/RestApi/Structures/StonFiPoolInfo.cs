using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.Dex.StonFi.RestApi;

public readonly record struct StonFiPoolInfo
{
    /// <summary>
    /// Address of the Pool.
    /// </summary>
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    /// <summary>
    /// Address of the Router.
    /// </summary>
    [JsonPropertyName("router_address")]
    public Address RouterAddress { get; init; }

    /// <summary>
    /// Amount of the first token (in basic token units).
    /// </summary>
    [JsonPropertyName("reserve0")]
    public Coins Reserve0 { get; init; }

    /// <summary>
    /// Amount of the second token (in basic token units).
    /// </summary>
    [JsonPropertyName("reserve1")]
    public Coins Reserve1 { get; init; }

    /// <summary>
    /// Address of the first Jetton token.
    /// </summary>
    [JsonPropertyName("token0_address")]
    public Address Token0Address { get; init; }

    /// <summary>
    /// Address of the second Jetton token.
    /// </summary>
    [JsonPropertyName("token1_address")]
    public Address Token1Address { get; init; }

    /// <summary>
    /// Total supply of LP tokens.
    /// </summary>
    [JsonPropertyName("lp_total_supply")]
    public Coins LpTotalSupply { get; init; }

    /// <summary>
    /// Total supply of LP tokens in USD.
    /// </summary>
    [JsonPropertyName("lp_total_supply_usd")]
    public decimal LpTotalSupplyUsd { get; init; }

    /// <summary>
    /// Liquidity pool fee value.
    /// </summary>
    [JsonPropertyName("lp_fee")]
    public ushort LpFee { get; init; }

    /// <summary>
    /// Protocol fee.
    /// </summary>
    [JsonPropertyName("protocol_fee")]
    public ushort ProtocolFee { get; init; }

    /// <summary>
    /// Address for receiving protocol fees.
    /// </summary>
    [JsonPropertyName("protocol_fee_address")]
    public Address ProtocolFeeAddress { get; init; }

    /// <summary>
    /// Amount of collected protocol fees of the first token (in basic token units).
    /// </summary>
    [JsonPropertyName("collected_token0_protocol_fee")]
    public Coins CollectedToken0ProtocolFee { get; init; }

    /// <summary>
    /// Amount of collected protocol fees of the second token (in basic token units).
    /// </summary>
    [JsonPropertyName("collected_token1_protocol_fee")]
    public Coins CollectedToken1ProtocolFee { get; init; }

    /// <summary>
    /// Price of a one LP token in USD.
    /// </summary>
    [JsonPropertyName("lp_price_usd")]
    public decimal LpPriceUsd { get; init; }

    [JsonPropertyName("apy_1d")]
    public decimal Apy1D { get; init; }

    [JsonPropertyName("apy_7d")]
    public decimal Apy7D { get; init; }

    [JsonPropertyName("apy_30d")]
    public decimal Apy30D { get; init; }

    [JsonPropertyName("volume_24h_usd")]
    public decimal Volume24HUsd { get; init; }

    [JsonPropertyName("deprecated")]
    public bool Deprecated { get; init; }

    [JsonPropertyName("popularity_index")]
    public decimal PopularityIndex { get; init; }
}