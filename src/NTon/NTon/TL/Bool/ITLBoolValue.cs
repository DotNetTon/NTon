namespace NTon.TL.Bool;

public interface ITLBoolValue : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == True.OpCode)
            return True.Instance;

        if (opCode == False.OpCode)
            return False.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                True.OpCode,
                False.OpCode
            ],
            opCode,
            ref reader
        );
    }
}