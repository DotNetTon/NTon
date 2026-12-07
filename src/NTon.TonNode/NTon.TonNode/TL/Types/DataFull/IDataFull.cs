using NTon.TL;

namespace NTon.TonNode.TL;

/// <summary>
/// Exposes a response on a request of a block data.
/// </summary>
public interface IDataFull : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == DataFullEmpty.OpCode)
            return DataFullEmpty.Instance;

        if (opCode == TonNodeDataFull.OpCode)
            return new TonNodeDataFull(ref reader);

        if (opCode == DataFullCompressed.OpCode)
            return new DataFullCompressed(ref reader);

        if (opCode == DataFullCompressedV2.OpCode)
            return new DataFullCompressedV2(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                DataFullEmpty.OpCode,
                TonNodeDataFull.OpCode,
                DataFullCompressed.OpCode,
                DataFullCompressedV2.OpCode
            ],
            opCode,
            ref reader
        );
    }
}