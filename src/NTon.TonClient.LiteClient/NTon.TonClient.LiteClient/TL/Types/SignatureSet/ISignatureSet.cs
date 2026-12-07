using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

public interface ISignatureSet : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    uint ValidatorSetHash { get; }
    uint CatchainSeqNo { get; }
    IReadOnlyList<Signature> Signatures { get; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == SignatureSetOrdinary.OpCode)
            return new SignatureSetOrdinary(ref reader);

        if (opCode == SignatureSetSimplex.OpCode)
            return new SignatureSetSimplex(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                SignatureSetOrdinary.OpCode,
                SignatureSetSimplex.OpCode
            ],
            opCode,
            ref reader
        );
    }
}