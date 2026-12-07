using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("cfg_vote_cfg#36 " +
    "min_tot_rounds:(## 8) " +
    "max_tot_rounds:(## 8) { min_tot_rounds <= max_tot_rounds } " +
    "min_wins:uint8 " +
    "max_losses:uint8 " +
    "min_store_sec:(## 32) " +
    "max_store_sec:(## 32) { min_store_sec <= max_store_sec } " +
    "bit_price:uint32 " +
    "cell_price:uint32 " +
    "= ConfigProposalSetup"
)]
public record ConfigProposalSetup : TLBSchema, IDeserializableTLBSchema<ConfigProposalSetup>
{
    internal const byte OpCode = 0x36;

    /// <summary>
    /// <para>The minimum number of rounds before a proposal can be applied.</para>
    /// <para>Currently, this parameter is not used:
    /// only <see cref="MaxTotRounds"/> (when the proposal will be rejected) and
    /// <see cref="MinWins"/> (when the proposal will be accepted) matter.</para>
    /// </summary>
    [JsonPropertyName("min_tot_rounds")]
    public byte MinTotRounds { get; init; }

    /// <summary>
    /// The maximum number of rounds, upon reaching which the proposal will automatically be rejected.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("max_tot_rounds")]
    public byte MaxTotRounds
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinTotRounds, nameof(MaxTotRounds));

            field = value;
        }
    }

    /// <summary>
    /// The required number of wins (3/4 of validators by the sum of the pledges must vote in favor).
    /// </summary>
    [JsonPropertyName("min_wins")]
    public byte MinWins { get; init; }

    /// <summary>
    /// The maximum number of losses, upon reaching which the proposal will automatically be rejected.
    /// </summary>
    [JsonPropertyName("max_losses")]
    public byte MaxLosses { get; init; }

    /// <summary>
    /// The minimum time interval during which the proposal will be stored.
    /// </summary>
    [JsonPropertyName("min_store_sec")]
    public uint MinStoreSec { get; init; }

    /// <summary>
    /// The maximum time interval during which the proposal will be stored.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("max_store_sec")]
    public uint MaxStoreSec
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinStoreSec, nameof(MaxTotRounds));

            field = value;
        }
    }

    /// <summary>
    /// The bit price of storing one bit or one cell of the proposal.
    /// </summary>
    [JsonPropertyName("bit_price")]
    public uint BitPrice { get; init; }

    /// <summary>
    /// The cell price of storing one bit or one cell of the proposal.
    /// </summary>
    [JsonPropertyName("cell_price")]
    public uint CellPrice { get; init; }

    /// <inheritdoc/>
    public ConfigProposalSetup() { }

    /// <inheritdoc/>
    public ConfigProposalSetup(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        MinTotRounds = slice.LoadUInt8();
        MaxTotRounds = slice.LoadUInt8();
        MinWins = slice.LoadUInt8();
        MaxLosses = slice.LoadUInt8();
        MinStoreSec = slice.LoadUInt32();
        MaxStoreSec = slice.LoadUInt32();
        BitPrice = slice.LoadUInt32();
        CellPrice = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 168;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8(MinTotRounds);
        builder.StoreUInt8(MaxTotRounds);
        builder.StoreUInt8(MinWins);
        builder.StoreUInt8(MaxLosses);
        builder.StoreUInt32(MinStoreSec);
        builder.StoreUInt32(MaxStoreSec);
        builder.StoreUInt32(BitPrice);
        builder.StoreUInt32(CellPrice);
    }
    public static ConfigProposalSetup Deserialize(ref CellSlice slice) => new(ref slice);
}