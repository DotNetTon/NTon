using NTon.TL;

namespace NTon.TonNode.TL;

public interface IPersistentStateSize : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == PersistentStateSize.OpCode)
            return new PersistentStateSize(ref reader);

        if (opCode == PersistentStateSizeNotFound.OpCode)
            return PersistentStateSizeNotFound.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                PersistentStateSize.OpCode,
                PersistentStateSizeNotFound.OpCode
            ],
            opCode,
            ref reader
        );
    }
}