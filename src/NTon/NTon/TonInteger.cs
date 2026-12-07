using System.Globalization;
using System.Numerics;

namespace NTon;

/// <summary>
/// Represents a typed TON integer.
/// </summary>
/// <inheritdoc cref="ITonInteger{T}"/>
public abstract class TonInteger<T> : ITonInteger<T>, IEquatable<TonInteger<T>>
    where T : IBinaryInteger<T>
{
    public virtual T Value { get; init; } = T.Zero;

    /// <summary>
    /// Initializes a new instance of the TON integer class from zero value.
    /// </summary>
    public TonInteger() { }

    /// <summary>
    /// Initializes a new instance of the TON integer class from a value.
    /// </summary>
    /// <param name="value">The integer value.</param>
    public TonInteger(T value) => Value = value;
    public override int GetHashCode() => Value.GetHashCode();
    public virtual bool Equals(TonInteger<T>? other) => other is not null && other.Value == Value;
    public override bool Equals(object? obj) => Equals(obj as TonInteger<T>);
    public override string ToString() => Value.ToString(null, CultureInfo.InvariantCulture);
    public static implicit operator T(TonInteger<T> value) => value.Value;
    public static bool operator ==(TonInteger<T> left, TonInteger<T> right) => left.Equals(right);
    public static bool operator !=(TonInteger<T> left, TonInteger<T> right) => !left.Equals(right);
    public static bool operator >(TonInteger<T> left, TonInteger<T> right) => left.Value > right.Value;
    public static bool operator >=(TonInteger<T> left, TonInteger<T> right) => left.Value >= right.Value;
    public static bool operator <(TonInteger<T> left, TonInteger<T> right) => left.Value < right.Value;
    public static bool operator <=(TonInteger<T> left, TonInteger<T> right) => left.Value <= right.Value;
    public static T operator +(TonInteger<T> left, TonInteger<T> right) => left.Value + right.Value;
    public static T operator -(TonInteger<T> left, TonInteger<T> right) => left.Value - right.Value;
    public static T operator /(TonInteger<T> left, TonInteger<T> right) => left.Value / right.Value;
    public static T operator *(TonInteger<T> left, TonInteger<T> right) => left.Value * right.Value;
    public static T operator %(TonInteger<T> left, TonInteger<T> right) => left.Value % right.Value;
    public static T operator ^(TonInteger<T> left, TonInteger<T> right) => left.Value ^ right.Value;
    public static T operator &(TonInteger<T> left, TonInteger<T> right) => left.Value & right.Value;
    public static T operator |(TonInteger<T> left, TonInteger<T> right) => left.Value | right.Value;
    public static T operator ~(TonInteger<T> value) => ~value.Value;
}