using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema(0xF644A6E6, "liteServer.signatureSet.ordinary#f644a6e6 " +
    "validator_set_hash:int " +
    "catchain_seqno:int " +
    "signatures:(vector liteServer.signature) " +
    "= liteServer.SignatureSet"
)]
public record SignatureSetOrdinary : TLSchema<SignatureSetOrdinary>, ISignatureSet
{
    public uint ValidatorSetHash { get; init; }
    public uint CatchainSeqNo { get; init; }
    public required IReadOnlyList<Signature> Signatures { get; init; }

    /// <inheritdoc/>
    public SignatureSetOrdinary() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SignatureSetOrdinary(ref TLReader reader)
    {
        ValidatorSetHash = reader.ReadUInt32();
        CatchainSeqNo = reader.ReadUInt32();
        Signatures = reader.ReadSchemas<Signature>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + 8 + ITLSchema.GetPayloadSize(Signatures, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(ValidatorSetHash);
        writer.Write(CatchainSeqNo);
        writer.WriteSchemas(Signatures, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SignatureSetOrdinary(ref reader);
}