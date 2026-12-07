using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Query;
using NTon.Crypto.Ed25519;
using NTon.TLB;
using NTon.Utils;

namespace NTon.TonNode.Validator.TLB;

[TLBSchema(0x566F7465, "config_proposal_vote#566f7465 " + // not real schema
    "query_id:uint64 " +
    "signature:bits512 " +
    "sign_tag:uint32 " +
    "idx:uint16 " +
    "phash:bits256 " +
    "= InternalMsgBody"
)]
public record ConfigProposalVote :
    OpCodeTLBSchema<ConfigProposalVote>,
    IDeserializableTLBSchema<ConfigProposalVote>,
    IQuerySchema
{
    public const int DefaultSignTag = 0x566F7445;
    public ulong QueryId { get; init; }
    public required Ed25519Signature Signature { get; init; }
    public uint SignTag { get; init; } = DefaultSignTag;
    public ushort ValidatorIndex { get; init; }
    public Hash ProposalHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public ConfigProposalVote() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigProposalVote(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Signature = new(ref slice);
        SignTag = slice.LoadUInt32();
        ValidatorIndex = slice.LoadUInt16();
        ProposalHash = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Signature);
        builder.StoreUInt32(SignTag);
        builder.StoreUInt16(ValidatorIndex);
        builder.StoreSchema(ProposalHash);
    }
    public static ConfigProposalVote CreateFromProposal(
        Ed25519KeyPair validatorKeyPair,
        ushort validatorIndex,
        ConfigProposal proposal
    ) => CreateFromProposal(validatorKeyPair, validatorIndex, proposal.GetHash());
    public static ConfigProposalVote CreateFromProposal(
        Ed25519KeyPair validatorKeyPair,
        ushort validatorIndex,
        Hash proposalHash
    )
    {
        Span<byte> buffer = stackalloc byte[38];

        BinaryPrimitives.WriteUInt32BigEndian(buffer, DefaultSignTag);
        BinaryPrimitives.WriteUInt16BigEndian(buffer[4..], validatorIndex);
        proposalHash.AsSpan().CopyTo(buffer[6..]);

        return new()
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Signature = validatorKeyPair.Sign(buffer),
            ValidatorIndex = validatorIndex,
            ProposalHash = proposalHash
        };
    }
    public static ConfigProposalVote Deserialize(ref CellSlice slice) => new(ref slice);
}