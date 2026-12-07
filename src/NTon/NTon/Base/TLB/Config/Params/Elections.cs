using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter contains the duration of different stages of elections and validators' work in the TON Blockchain.
/// For each validation period, there is an election_id equal to the UNIX-format time at the start of the validation.
/// You can get the current election_id (if elections are ongoing) or the past one by invoking the Elector contract's
/// respective get-methods active_election_id and past_election_ids.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-15-elections-timing"/>
[TLBSchema("_ " +
    "validators_elected_for:uint32 " +
    "elections_start_before:uint32 " +
    "elections_end_before:uint32 " +
    "stake_held_for:uint32 " +
    "= ConfigParam 15"
)]
public record Elections : TLBSchema, IConfigParam, IDeserializableTLBSchema<Elections>
{
    public static int Key => 15;

    /// <summary>
    /// The number of seconds the elected validators perform their role (one round).
    /// </summary>
    [JsonPropertyName("validators_elected_for")]
    public uint ValidatorsElectedFor { get; init; }

    /// <summary>
    /// The seconds before the end of the current round, when the election process for the next period will start.
    /// </summary>
    [JsonPropertyName("elections_start_before")]
    public uint ElectionsStartBefore { get; init; }

    /// <summary>
    /// The seconds before the end of the current round, the validators for the next round will be chosen.
    /// </summary>
    [JsonPropertyName("elections_end_before")]
    public uint ElectionsEndBefore { get; init; }

    /// <summary>
    /// The period for which a validator’s stake is held (for handling complaints) after the round expires.
    /// </summary>
    [JsonPropertyName("stake_held_for")]
    public uint StakeHeldFor { get; init; }

    /// <inheritdoc/>
    public Elections() { }

    /// <inheritdoc/>
    public Elections(ref CellSlice slice) : base(ref slice)
    {
        ValidatorsElectedFor = slice.LoadUInt32();
        ElectionsStartBefore = slice.LoadUInt32();
        ElectionsEndBefore = slice.LoadUInt32();
        StakeHeldFor = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 128;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(ValidatorsElectedFor);
        builder.StoreUInt32(ElectionsStartBefore);
        builder.StoreUInt32(ElectionsEndBefore);
        builder.StoreUInt32(StakeHeldFor);
    }
    public static Elections Deserialize(ref CellSlice slice) => new(ref slice);
}