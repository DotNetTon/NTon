using NTon.TL;
using NTon.TonNode.SignatureSet;

namespace NTon.TonNode.TL;

public interface ITLSignatureSet : IDeserializableTLSchema, ISignatureSet
{
    static bool ITLSchema.IsBoxed => true;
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