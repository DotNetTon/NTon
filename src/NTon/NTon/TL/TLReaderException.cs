namespace NTon.TL;

public class TLReaderException(string message, ref TLReader reader) : IOException(message)
{
    public ReadOnlyMemory<byte> ReaderData { get; } = reader.Data.ToArray();
}