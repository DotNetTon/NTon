using NTon.TL;

namespace NTon.TonNode.TL;

public interface IPreparedBlock : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == PreparedBlock.OpCode)
            return PreparedBlock.Instance;

        if (opCode == NotFoundBlock.OpCode)
            return NotFoundBlock.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                PreparedBlock.OpCode,
                NotFoundBlock.OpCode
            ],
            opCode,
            ref reader
        );
    }
}