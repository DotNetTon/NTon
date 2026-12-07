using NTon.FEC.TL;
using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

public interface IRldpMessagePart : IRldpTLSchema, IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    Hash TransferId { get; }
    IFecType FecType { get; }
    int Part { get; }
    long TotalSize { get; }
    int SeqNo { get; }
    ByteArray Data { get; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == RldpMessagePartV1.OpCode)
            return new RldpMessagePartV1(ref reader);

        if (opCode == RldpMessagePartV2.OpCode)
            return new RldpMessagePartV2(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                RldpMessagePartV1.OpCode,
                RldpMessagePartV2.OpCode
            ],
            opCode,
            ref reader
        );
    }
}