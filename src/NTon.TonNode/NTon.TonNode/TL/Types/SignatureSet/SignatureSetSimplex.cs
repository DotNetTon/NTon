using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TonNode.Consensus.TL;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.signatureSet.simplex " +
    "final:Bool " +
    "cc_seqno:int " +
    "validator_set_hash:int " +
    "signatures:(vector tonNode.blockSignature) " +
    "session_id:int256 " +
    "slot:int " +
    "candidate:consensus.CandidateHashData " +
    "= tonNode.SignatureSet"
)]
public record SignatureSetSimplex :
    SignatureSet<SignatureSetSimplex>,
    IDeserializableTLSchema,
    ISignatureSetSimplex
{
    [JsonPropertyName("final")]
    public bool Final { get; init; }

    [JsonPropertyName("session_id")]
    public Hash SessionId { get; init; } = Hash.Zero;

    [JsonPropertyName("slot")]
    public int Slot { get; init; }

    [JsonPropertyName("candidate")]
    public required ICandidateHashData Candidate { get; init; }

    private Hash? _candidateHash;

    /// <inheritdoc/>
    public SignatureSetSimplex() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SignatureSetSimplex(ref TLReader reader) : base(ref reader)
    {
        Final = reader.ReadBool();
        CatchainSeqNo = reader.ReadUInt32();
        ValidatorSetHash = reader.ReadUInt32();
        Signatures = reader.ReadSchemasUnique<BlockSignature, Hash>(x => x.Who).AsReadOnly();
        SessionId = new(ref reader);
        Slot = reader.ReadInt32();

        int startPos = reader.Position;
        Candidate = reader.ReadSchema<ICandidateHashData>();
        _candidateHash = Hash.FromSha256Hash(reader.Data[startPos..reader.Position]);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ITLSchema.GetPayloadSize(Signatures, false) +
            SessionId.GetPayloadSize(false) +
            Candidate.GetPayloadSize(true) +
            16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Final);
        writer.Write(CatchainSeqNo);
        writer.Write(ValidatorSetHash);
        writer.WriteSchemas(Signatures, false);
        writer.WriteSchema(SessionId, false);
        writer.Write(Slot);
        writer.WriteSchema(Candidate, true);
    }
    public Hash GetCandidateHash() => _candidateHash ??= Candidate.GetHash();
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SignatureSetSimplex(ref reader);
}