using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter indicates under what conditions proposals to change the TON configuration are accepted.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-11-config-params"/>
[TLBSchema("cfg_vote_setup#91 " +
    "normal_params:^ConfigProposalSetup " +
    "critical_params:^ConfigProposalSetup " +
    "= ConfigVotingSetup"
)]
[TLBSchema("_ ConfigVotingSetup = ConfigParam 11")]
public record ConfigVotingSetup : TLBSchema, IConfigParam, IDeserializableTLBSchema<ConfigVotingSetup>
{
    internal const byte OpCode = 0x91;
    public static int Key => 11;

    [JsonPropertyName("normal_params")]
    public required ConfigProposalSetup NormalParams { get; init; }

    [JsonPropertyName("critical_params")]
    public required ConfigProposalSetup CriticalParams { get; init; }

    /// <inheritdoc/>
    public ConfigVotingSetup() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigVotingSetup(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        NormalParams = slice.LoadRef<ConfigProposalSetup>();
        CriticalParams = slice.LoadRef<ConfigProposalSetup>();
    }
    public override int GetPayloadSize() => 8;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreRefSchema(NormalParams);
        builder.StoreRefSchema(CriticalParams);
    }
    public static ConfigVotingSetup Deserialize(ref CellSlice slice) => new(ref slice);
}