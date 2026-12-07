namespace NTon.Utils;

public static class BytesConvertibleCore
{
    /// <summary>
    /// Converts bytes to a string with specified encoding.
    /// </summary>
    /// <param name="bytes">The bytes to convert.</param>
    /// <param name="encoding">Encoding of a string.</param>
    /// <returns>The string that represents the bytes of this instance of the object.</returns>
    /// <exception cref="NotSupportedException"/>
    /// <inheritdoc cref="Convert.ToBase64String(byte[])" path="/exception"/>
    /// <inheritdoc cref="Convert.ToHexString(byte[])" path="/exception"/>
    public static string EncodeBytes(ReadOnlySpan<byte> bytes, BytesEncoding encoding)
    {
        return encoding switch
        {
            BytesEncoding.Base64 => Convert.ToBase64String(bytes),
            BytesEncoding.Hex => Convert.ToHexString(bytes),
            _ => throw new NotSupportedException($"Unsupported byte encoding '{encoding}'.")
        };
    }
}