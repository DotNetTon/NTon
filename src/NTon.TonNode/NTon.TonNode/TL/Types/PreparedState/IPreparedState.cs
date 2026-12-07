using NTon.TL;

namespace NTon.TonNode.TL;

public interface IPreparedState : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == NotFoundState.OpCode)
            return NotFoundState.Instance;

        if (opCode == PreparedState.OpCode)
            return PreparedState.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                NotFoundState.OpCode,
                PreparedState.OpCode
            ],
            opCode,
            ref reader
        );
    }
}