namespace NTon.Adnl.TL;

public readonly ref struct QuicRequestSlim
{
    public bool IsQuery { get; }
    public ReadOnlySpan<byte> Data { get; }
    public QuicRequestSlim(ReadOnlySpan<byte> payload)
    {
        TLReader reader = new(payload);
        uint opCode = reader.ReadUInt32();

        if (opCode == QuicQuery.OpCode)
            IsQuery = true;
        else if (opCode != QuicMessage.OpCode)
            throw TLSchemaExtensions.OpCodeInvalidException([QuicQuery.OpCode, QuicMessage.OpCode], opCode, ref reader);

        Data = reader.ReadTLArray();
    }
}