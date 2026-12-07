using NTon.TL;

namespace NTon.TonNode.TL;

public interface IOutMsgQueueProof : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == OutMsgQueueProof.OpCode)
            return new OutMsgQueueProof(ref reader);

        if (opCode == OutMsgQueueProofEmpty.OpCode)
            return OutMsgQueueProofEmpty.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                OutMsgQueueProof.OpCode,
                OutMsgQueueProofEmpty.OpCode
            ],
            opCode,
            ref reader
        );
    }
}