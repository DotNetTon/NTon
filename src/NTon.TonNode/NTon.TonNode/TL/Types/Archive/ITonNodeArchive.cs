using NTon.TL;

namespace NTon.TonNode.TL;

public interface ITonNodeArchive : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == ArchiveNotFound.OpCode)
            return ArchiveNotFound.Instance;

        if (opCode == ArchiveInfo.OpCode)
            return new ArchiveInfo(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                ArchiveNotFound.OpCode,
                ArchiveInfo.OpCode
            ],
            opCode,
            ref reader
        );
    }
}