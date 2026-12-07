using System.Numerics;

namespace NTon;

/// <summary>
/// Exposes a TON integer.
/// </summary>
public interface ITonInteger;

/// <summary>
/// Exposes a typed TON integer.
/// </summary>
/// <typeparam name="T">The type of the integer value.</typeparam>
public interface ITonInteger<out T> : ITonInteger
    where T : IBinaryInteger<T>
{
    /// <summary>
    /// The value of this integer.
    /// </summary>
    T Value { get; }

    /// <inheritdoc cref="Object.ToString()"/>
    string ToString();
}