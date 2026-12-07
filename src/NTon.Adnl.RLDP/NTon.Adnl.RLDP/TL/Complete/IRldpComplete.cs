using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

public interface IRldpComplete : IRldpTLSchema, IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    Hash TransferId { get; }
    int Part { get; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == RldpCompleteV1.OpCode)
            return new RldpCompleteV1(ref reader);

        if (opCode == RldpCompleteV2.OpCode)
            return new RldpCompleteV2(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                RldpCompleteV1.OpCode,
                RldpCompleteV2.OpCode
            ],
            opCode,
            ref reader
        );
    }
}