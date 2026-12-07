using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace NTon;

/// <summary>
/// Defines a mechanism for parsing a string to a <see cref="ITonInteger{T}"/>.
/// </summary>
/// <typeparam name="TSelf">The type that implements this interface.</typeparam>
/// <typeparam name="T">The native integer type.</typeparam>
/// <inheritdoc cref="ITonInteger{T}"/>
/// <inheritdoc cref="IParsable{TSelf}"/>
public interface IParsableTonInteger<TSelf, T> : ITonInteger<T>, ISpanParsable<TSelf>
    where TSelf : IParsableTonInteger<TSelf, T>
    where T : IBinaryInteger<T>
{
    /// <inheritdoc cref="INumberBase{T}.Parse(ReadOnlySpan{byte}, NumberStyles, IFormatProvider)"/>
    public static virtual TSelf Parse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider)
        => T.Parse(utf8Text, style, provider);
    static TSelf IParsable<TSelf>.Parse(string s, IFormatProvider? provider) => T.Parse(s, provider);
    static TSelf ISpanParsable<TSelf>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => T.Parse(s, provider);
    static bool IParsable<TSelf>.TryParse(
        [NotNullWhen(true)] string? s,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out TSelf result
    )
    {
        if (T.TryParse(s, provider, out T? instance))
        {
            result = instance;

            return true;
        }

        result = default;

        return false;
    }
    static bool ISpanParsable<TSelf>.TryParse(
        ReadOnlySpan<char> s,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out TSelf result
    )
    {
        if (T.TryParse(s, provider, out T? instance))
        {
            result = instance;

            return true;
        }

        result = default;

        return false;
    }
    static abstract implicit operator TSelf(T value);
    static abstract explicit operator T(TSelf value);
}