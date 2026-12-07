using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.signatureSet.simplex " +
    "cc_seqno:int " +
    "validator_set_hash:int " +
    "signatures:(vector liteServer.signature) " +
    "session_id:int256 " +
    "slot:int " +
    "candidate:bytes " +
    "= liteServer.SignatureSet"
)]
public record SignatureSetSimplex : TLSchema<SignatureSetSimplex>, ISignatureSet
{
    public uint CatchainSeqNo { get; init; }
    public uint ValidatorSetHash { get; init; }
    public required IReadOnlyList<Signature> Signatures { get; init; }
    public Hash SessionId { get; init; } = Hash.Zero;
    public int Slot { get; init; }
    public ByteArray Candidate { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public SignatureSetSimplex() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SignatureSetSimplex(ref TLReader reader)
    {
        CatchainSeqNo = reader.ReadUInt32();
        ValidatorSetHash = reader.ReadUInt32();
        Signatures = reader.ReadSchemas<Signature>().AsReadOnly();
        SessionId = new(ref reader);
        Slot = reader.ReadInt32();
        Candidate = reader.ReadTLArray().ToArray();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ITLSchema.GetPayloadSize(Signatures, false) +
            SessionId.GetPayloadSize(false) +
            Candidate.GetPayloadSize(false) +
            12;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(CatchainSeqNo);
        writer.Write(ValidatorSetHash);
        writer.WriteSchemas(Signatures, false);
        writer.WriteSchema(SessionId, false);
        writer.Write(Slot);
        writer.WriteSchema(Candidate, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SignatureSetSimplex(ref reader);
}