using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB;
using NTon.Base.TLB.Crypto;
using NTon.TL;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TonNode.Consensus.TL;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.TLB.Blocks;

[TLBSchema("block_signatures_simplex#12 " +
    "validator_list_hash_short:uint32 " +
    "catchain_seqno:uint32 " +
    "sig_count:uint32 " +
    "sig_weight:uint64 " +
    "signatures:(HashmapE 16 CryptoSignaturePair) " +
    "session_id:bits256 " +
    "slot:uint32 " +
    "candidate_data:^Cell " +
    "= BlockSignatures"
)]
public record BlockSignaturesSimplex : BlockSignatures, ISignatureSetSimplex
{
    public const byte OpCode = 0x12;

    [JsonIgnore]
    public bool Final => true;

    [JsonPropertyName("session_id")]
    public Hash SessionId { get; init; } = Hash.Zero;

    [JsonPropertyName("slot")]
    public int Slot { get; init; }

    [JsonPropertyName("candidate_data")]
    public required ICandidateHashData Candidate { get; init; }

    private Hash? _candidateHash;

    /// <inheritdoc/>
    public BlockSignaturesSimplex(IReadOnlyList<CryptoSignaturePair> signatures) : base(signatures) { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal BlockSignaturesSimplex(ref CellSlice slice) : base(ref slice)
    {
        SessionId = new(ref slice);
        Slot = slice.LoadInt32();

        Cell candidateData = slice.LoadRef();
        int bufferLength = SnakeData.CalculateLength(candidateData);
        Span<byte> buffer = stackalloc byte[bufferLength];

        SnakeData.LoadTo(candidateData, buffer);
        Candidate = TLSchemaMap.DeserializeSchema<ICandidateHashData>(buffer);
        _candidateHash = Hash.FromSha256Hash(buffer);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreSchema(SessionId);
        builder.StoreInt32(Slot);

        CellBuilder innerBuilder = Cell.BeginCell();
        SnakeData.Store(ref innerBuilder, Candidate.ToBytes(true));

        builder.StoreRef(innerBuilder.EndCell());
    }
    public Hash GetCandidateHash() => _candidateHash ??= Candidate.GetHash();
}