using System.Text;

namespace NTon.Utils;

public readonly ref struct StringWriter
{
    public int BytesCount { get; }

    private readonly Span<char> _chars;
    private readonly Encoding _encoding;
    public StringWriter(string value, Span<char> chars, Encoding encoding)
    {
        if (!value.TryCopyTo(chars))
            throw new InvalidOperationException("Can't copy string to chars array.");

        _encoding = encoding;
        _chars = chars;
        BytesCount = encoding.GetByteCount(chars);
    }
    public void Write(Span<byte> destination)
    {
        if (_encoding.GetBytes(_chars, destination) != BytesCount)
            throw new InvalidOperationException("The count of write bytes not equals calculated length.");
    }
}