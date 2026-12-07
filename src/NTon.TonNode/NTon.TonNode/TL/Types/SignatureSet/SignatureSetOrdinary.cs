using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.signatureSet.ordinary " +
    "cc_seqno:int " +
    "validator_set_hash:int " +
    "signatures:(vector tonNode.blockSignature) " +
    "= tonNode.SignatureSet"
)]
public record SignatureSetOrdinary :
    SignatureSet<SignatureSetOrdinary>,
    IDeserializableTLSchema,
    ISignatureSetOrdinary
{
    /// <inheritdoc/>
    public SignatureSetOrdinary() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SignatureSetOrdinary(ref TLReader reader) : base(ref reader)
    {
        CatchainSeqNo = reader.ReadUInt32();
        ValidatorSetHash = reader.ReadUInt32();
        Signatures = reader.ReadSchemasUnique<BlockSignature, Hash>(x => x.Who).AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Signatures, false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(CatchainSeqNo);
        writer.Write(ValidatorSetHash);
        writer.WriteSchemas(Signatures, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SignatureSetOrdinary(ref reader);
}