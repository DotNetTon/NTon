namespace NTon.Utils;

/// <summary>
/// Exposes a byte convertible object.
/// </summary>
/// <typeparam name="T">The type of the object to convert.</typeparam>
public interface IBytesConvertible<out T>
    where T : IBytesConvertible<T>
{
    /// <summary>
    /// Deserializes a new instance of the object from a HEX string.
    /// </summary>
    /// <param name="s">A HEX string.</param>
    /// <returns>The new instance of the object.</returns>
    /// <inheritdoc cref="Convert.FromHexString(string)" path="/exception"/>
    static abstract T FromHex(string s);

    /// <summary>
    /// Deserializes a new instance of the object from a Base64 string.
    /// </summary>
    /// <param name="s">A Base64 string.</param>
    /// <returns>The new instance of the object.</returns>
    /// <inheritdoc cref="Convert.FromBase64String(string)" path="/exception"/>
    static abstract T FromBase64(string s);

    /// <summary>
    /// Deserializes a new instance of the object from a string with the specified encoding.
    /// </summary>
    /// <param name="s">A string containing bytes in encoded form.</param>
    /// <param name="encoding">Encoding of a string.</param>
    /// <returns>The new instance of the object.</returns>
    /// <exception cref="NotSupportedException"/>
    /// <inheritdoc cref="FromBase64" path="/exception"/>
    /// <inheritdoc cref="FromHex" path="/exception"/>
    public static virtual T FromString(string s, BytesEncoding encoding)
    {
        return encoding switch
        {
            BytesEncoding.Base64 => T.FromBase64(s),
            BytesEncoding.Hex => T.FromHex(s),
            _ => throw new NotSupportedException($"Unsupported byte encoding '{encoding}'.")
        };
    }

    /// <summary>
    /// Serializes this instance of the object to bytes and converts it to a string with specified encoding.
    /// </summary>
    /// <inheritdoc cref="BytesConvertibleCore.EncodeBytes"/>
    string ToString(BytesEncoding encoding);
}