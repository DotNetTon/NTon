namespace NTon.TL;

public class TLWriterException(string message, ref TLWriter writer) : IOException(message)
{
    public ReadOnlyMemory<byte> WriterData { get; } = writer.Data.ToArray();
}