using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents the stake parameters configuration in the TON Blockchain.
/// In many blockchain systems, especially those using the Proof-of-Stake or Delegated Proof-of-Stake consensus algorithm,
/// cryptocurrency owners native to the network can "stake" their tokens to become validators and earn rewards.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-17-stake-limits"/>
[TLBSchema("_ min_stake:Grams max_stake:Grams min_total_stake:Grams max_stake_factor:uint32 = ConfigParam 17")]
public record StakeLimits : TLBSchema, IConfigParam, IDeserializableTLBSchema<StakeLimits>
{
    public static int Key => 17;

    /// <summary>
    /// The minimum amount of Toncoin that an interested party needs to stake to participate in the validation process.
    /// </summary>
    [JsonPropertyName("min_stake")]
    public Grams MinStake { get; init; } = Grams.Zero;

    /// <summary>
    /// The maximum amount of Toncoin that an interested party can stake.
    /// </summary>
    [JsonPropertyName("max_stake")]
    public Grams MaxStake { get; init; } = Grams.Zero;

    /// <summary>
    /// The minimum total amount of Toncoin that the chosen set of validators must hold.
    /// </summary>
    [JsonPropertyName("min_total_stake")]
    public Grams MinTotalStake { get; init; } = Grams.Zero;

    /// <summary>
    /// This parameter is a multiplier indicating how many times the maximum effective stake (pledge)
    /// can exceed the minimum stake sent by any other validator.
    /// </summary>
    [JsonPropertyName("max_stake_factor")]
    public uint MaxStakeFactor { get; init; }

    /// <inheritdoc/>
    public StakeLimits() { }

    /// <inheritdoc/>
    public StakeLimits(ref CellSlice slice) : base(ref slice)
    {
        MinStake = new(ref slice);
        MaxStake = new(ref slice);
        MinTotalStake = new(ref slice);
        MaxStakeFactor = slice.LoadUInt32();
    }
    public override int GetPayloadSize() =>
        MinStake.GetPayloadSize() +
        MaxStake.GetPayloadSize() +
        MinTotalStake.GetPayloadSize() +
        32;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(MinStake);
        builder.StoreSchema(MaxStake);
        builder.StoreSchema(MinTotalStake);
        builder.StoreUInt32(MaxStakeFactor);
    }
    public static StakeLimits Deserialize(ref CellSlice slice) => new(ref slice);
}