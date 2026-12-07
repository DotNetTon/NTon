namespace NTon.Adnl.TL;

public readonly ref struct QuicAnswerSlim
{
    public ReadOnlySpan<byte> Data { get; }
    public QuicAnswerSlim(ReadOnlySpan<byte> payload)
    {
        TLReader reader = new(payload);
        uint opCode = reader.ReadUInt32();

        if (opCode != QuicAnswer.OpCode)
            throw TLSchemaExtensions.OpCodeInvalidException(QuicAnswer.OpCode, opCode, ref reader);

        Data = reader.ReadTLArray();
    }
}