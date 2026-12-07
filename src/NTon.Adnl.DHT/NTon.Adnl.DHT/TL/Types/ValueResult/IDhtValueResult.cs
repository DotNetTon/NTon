using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Exposes a TL structure indicating the DHT value found result.
/// </summary>
public interface IDhtValueResult : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == DhtValueFound.OpCode)
            return new DhtValueFound(ref reader);

        if (opCode == DhtValueNotFound.OpCode)
            return new DhtValueNotFound(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                DhtValueFound.OpCode,
                DhtValueNotFound.OpCode
            ],
            opCode,
            ref reader
        );
    }
}