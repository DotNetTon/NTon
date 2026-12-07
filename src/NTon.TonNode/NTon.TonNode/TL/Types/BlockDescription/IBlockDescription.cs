using NTon.TL;

namespace NTon.TonNode.TL;

public interface IBlockDescription : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == BlockDescriptionEmpty.OpCode)
            return BlockDescriptionEmpty.Instance;

        if (opCode == TonNodeBlockDescription.OpCode)
            return new TonNodeBlockDescription(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                BlockDescriptionEmpty.OpCode,
                TonNodeBlockDescription.OpCode
            ],
            opCode,
            ref reader
        );
    }
}