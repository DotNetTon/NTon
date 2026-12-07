namespace NTon.Adnl.TL;

public interface IAdnlQuic : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == QuicAnswer.OpCode)
            return new QuicAnswer(ref reader);

        if (opCode == QuicMessage.OpCode)
            return new QuicMessage(ref reader);

        if (opCode == QuicQuery.OpCode)
            return new QuicQuery(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                QuicAnswer.OpCode,
                QuicMessage.OpCode,
                QuicQuery.OpCode
            ],
            opCode,
            ref reader
        );
    }
}