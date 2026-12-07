using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.TonNode.Validator.TLB;

[TLBSchema(0x6E565052, "register_voting_proposal#6e565052 " + // not real schema
    "query_id:uint64 " +
    "expire_at:int32 " +
    "proposal:^ConfigProposal " +
    "is_critical:bool " +
    "= InternalMsgBody"
)]
public record RegisterVotingProposal :
    OpCodeTLBSchema<RegisterVotingProposal>,
    IDeserializableTLBSchema<RegisterVotingProposal>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public uint ExpireAt { get; init; }
    public required ConfigProposal Proposal { get; init; }
    public bool IsCritical { get; init; }

    /// <inheritdoc/>
    public RegisterVotingProposal() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RegisterVotingProposal(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        ExpireAt = slice.LoadUInt32();
        Proposal = slice.LoadRef<ConfigProposal>();
        IsCritical = slice.LoadBit();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreUInt32(ExpireAt);
        builder.StoreRefSchema(Proposal);
        builder.StoreBit(IsCritical);
    }
    public static RegisterVotingProposal Deserialize(ref CellSlice slice) => new(ref slice);
}