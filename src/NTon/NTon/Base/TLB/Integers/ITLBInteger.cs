using System.Numerics;
using NTon.TLB;
using NTon.Utils;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Exposes a <see cref="ITLBSchema"/> wrapper for native integers.
/// </summary>
/// <inheritdoc cref="ITonInteger{T}"/>
public interface ITLBInteger<out T> : ITonInteger<T>, ITLBSchema
    where T : IBinaryInteger<T>, IMinMaxValue<T>
{
    /// <inheritdoc cref="IntegerExtension{T}.BitsCount"/>
    static abstract int BitsCount { get; }

    /// <inheritdoc cref="IntegerExtension{T}.BytesCount"/>
    static abstract int BytesCount { get; }
}