using System.Text;

namespace NTon.Utils;

public static class StringUtils
{
    public static void ToBytes(ReadOnlySpan<char> chars, Span<byte> buffer, Encoding encoding)
    {
        int writtenBytes = encoding.GetBytes(chars, buffer);

        if (writtenBytes != buffer.Length)
        {
            throw new InvalidOperationException(
                $"The count of written bytes ({writtenBytes}) does not equal the buffer length ({buffer.Length})."
            );
        }
    }
}