using NTon.TL;

namespace NTon.TonNode.TL;

public interface IPreparedProof : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == PreparedProof.OpCode)
            return PreparedProof.Instance;

        if (opCode == PreparedProofEmpty.OpCode)
            return PreparedProofEmpty.Instance;

        if (opCode == PreparedProofLink.OpCode)
            return PreparedProofLink.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                PreparedProof.OpCode,
                PreparedProofEmpty.OpCode,
                PreparedProofLink.OpCode
            ],
            opCode,
            ref reader
        );
    }
}