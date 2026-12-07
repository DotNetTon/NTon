using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/PoolInfo</remarks>
public readonly record struct PoolInfo
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    /// <summary>
    /// APY in percent.
    /// </summary>
    [JsonPropertyName("apy")]
    public decimal APY { get; init; }

    /// <summary>
    /// Current number of nominators.
    /// </summary>
    [JsonPropertyName("current_nominators")]
    public int CurrentNominators { get; init; }

    /// <summary>
    /// Current nomination cycle ending timestamp.
    /// </summary>
    [JsonPropertyName("cycle_end")]
    public uint CycleEnd { get; init; }

    [JsonPropertyName("cycle_length")]
    public uint? CycleLength { get; init; }

    /// <summary>
    /// Current nomination cycle beginning timestamp.
    /// </summary>
    [JsonPropertyName("cycle_start")]
    public uint CycleStart { get; init; }

    [JsonPropertyName("implementation")]
    public PoolImplementationType Implementation { get; init; }

    /// <summary>
    /// For liquid staking master account of Jetton.
    /// </summary>
    [JsonPropertyName("liquid_jetton_master")]
    public Address? LiquidJettonMaster { get; init; }

    /// <summary>
    /// Maximum number of nominators.
    /// </summary>
    [JsonPropertyName("max_nominators")]
    public int MaxNominators { get; init; }

    /// <summary>
    /// Maximum number of nominators.
    /// </summary>
    [JsonPropertyName("min_stake")]
    public Coins MinStake { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    /// <summary>
    /// Total stake of all nominators.
    /// </summary>
    [JsonPropertyName("nominators_stake")]
    public Coins NominatorsStake { get; init; }

    [JsonPropertyName("total_amount")]
    public Coins TotalAmount { get; init; }

    /// <summary>
    /// Stake of validator.
    /// </summary>
    [JsonPropertyName("validator_stake")]
    public Coins ValidatorStake { get; init; }

    /// <summary>
    /// This pool has verified source code or managed by trusted company.
    /// </summary>
    [JsonPropertyName("verified")]
    public bool Verified { get; init; }
}