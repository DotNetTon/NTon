using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

public interface IRldpConfirm : IRldpTLSchema, IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    Hash TransferId { get; }
    int Part { get; }
    int SeqNo { get; init; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == RldpConfirmV1.OpCode)
            return new RldpConfirmV1(ref reader);

        if (opCode == RldpConfirmV2.OpCode)
            return new RldpConfirmV2(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                RldpConfirmV1.OpCode,
                RldpConfirmV2.OpCode
            ],
            opCode,
            ref reader
        );
    }
}