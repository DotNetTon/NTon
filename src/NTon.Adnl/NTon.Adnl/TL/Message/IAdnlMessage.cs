namespace NTon.Adnl.TL;

public interface IAdnlMessage : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == AdnlAnswer.OpCode)
            return new AdnlAnswer(ref reader);

        if (opCode == AdnlConfirmChannel.OpCode)
            return new AdnlConfirmChannel(ref reader);

        if (opCode == AdnlCreateChannel.OpCode)
            return new AdnlCreateChannel(ref reader);

        if (opCode == AdnlCustom.OpCode)
            return new AdnlCustom(ref reader);

        if (opCode == AdnlNop.OpCode)
            return AdnlNop.Instance;

        if (opCode == AdnlPart.OpCode)
            return new AdnlPart(ref reader);

        if (opCode == AdnlQuery.OpCode)
            return new AdnlQuery(ref reader);

        if (opCode == AdnlReinit.OpCode)
            return new AdnlReinit(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                AdnlAnswer.OpCode,
                AdnlConfirmChannel.OpCode,
                AdnlCreateChannel.OpCode,
                AdnlCustom.OpCode,
                AdnlNop.OpCode,
                AdnlPart.OpCode,
                AdnlQuery.OpCode,
                AdnlReinit.OpCode
            ],
            opCode,
            ref reader
        );
    }
}