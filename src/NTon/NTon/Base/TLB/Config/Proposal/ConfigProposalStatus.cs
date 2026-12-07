using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.Base.TLB.Stack;
using NTon.TLB;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.Config;

[TLBSchema("cfg_proposal_status#ce " +
    "expires:uint32 " +
    "proposal:^ConfigProposal " +
    "is_critical:Bool " +
    "voters:(HashmapE 16 True) " +
    "remaining_weight:int64 " +
    "validator_set_id:uint256 " +
    "rounds_remaining:uint8 " +
    "wins:uint8 " +
    "losses:uint8 " +
    "= ConfigProposalStatus"
)]
public record ConfigProposalStatus :
    TLBSchema,
    IDeserializableTLBSchema<ConfigProposalStatus>,
    IDeserializableVmStackSchema<ConfigProposalStatus>
{
    internal const byte OpCode = 0xCE;

    [JsonPropertyName("expires")]
    public uint Expires { get; init; }

    [JsonPropertyName("proposal")]
    public required ConfigProposal Proposal { get; init; }

    [JsonPropertyName("is_critical")]
    public bool IsCritical { get; init; }

    [JsonPropertyName("voters")]
    public HashMapE<TLBUInt16, TLBUInt32> Voters { get; } = new(TLBUInt16.BitsCount);

    [JsonPropertyName("remaining_weight")]
    public long RemainingWeight { get; init; }

    [JsonPropertyName("validator_set_id")]
    public Hash ValidatorSetId { get; init; } = Hash.Zero;

    [JsonPropertyName("rounds_remaining")]
    public byte RoundsRemaining { get; init; }

    [JsonPropertyName("wins")]
    public byte Wins { get; init; }

    [JsonPropertyName("losses")]
    public byte Losses { get; init; }

    /// <inheritdoc/>
    public ConfigProposalStatus() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigProposalStatus(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        Expires = slice.LoadUInt32();
        Proposal = slice.LoadRef<ConfigProposal>();
        IsCritical = slice.LoadBit();
        Voters.Deserialize(ref slice);
        RemainingWeight = slice.LoadInt64();
        ValidatorSetId = new(ref slice);
        RoundsRemaining = slice.LoadUInt8();
        Wins = slice.LoadUInt8();
        Losses = slice.LoadUInt8();
    }

    /// <inheritdoc cref="VmStackSchema(ref VmStackReader)"/>
    [SetsRequiredMembers]
    public ConfigProposalStatus(ref VmStackReader reader)
    {
        Expires = reader.LoadInteger<uint>();
        IsCritical = reader.LoadBool();
        Proposal = reader.Values.Pop<VmValueTuple>().LoadVmStackSchema<ConfigProposal>();
        ValidatorSetId = reader.LoadHash();

        VmValueTuple? entry = reader.Values.PopMaybe<VmValueTuple>();
        UInt32 timestamp = 0;

        while (entry is not null)
        {
            VmStackReader entryReader = entry.BeginParse();

            Voters.Add(entryReader.LoadInteger<ushort>(), timestamp);
            entry = entry.PopMaybe<VmValueTuple>();
            entryReader.EndParse();
        }

        RemainingWeight = reader.LoadInteger<long>();
        RoundsRemaining = reader.LoadInteger<byte>();
        Losses = reader.LoadInteger<byte>();
        Wins = reader.LoadInteger<byte>();
    }
    public override int GetPayloadSize() => 386;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt32(Expires);
        builder.StoreRefSchema(Proposal);
        builder.StoreBit(IsCritical);
        builder.StoreSchema(Voters);
        builder.StoreInt64(RemainingWeight);
        builder.StoreSchema(ValidatorSetId);
        builder.StoreUInt8(RoundsRemaining);
        builder.StoreUInt8(Wins);
        builder.StoreUInt8(Losses);
    }
    public void Serialize(ref VmStackWriter writer) => throw new NotImplementedException();
    public static ConfigProposalStatus Deserialize(ref CellSlice slice) => new(ref slice);
    public static ConfigProposalStatus Deserialize(ref VmStackReader reader) => new(ref reader);
}