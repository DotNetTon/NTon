using System.Numerics;
using NTon.TLB;

namespace NTon.Base.TLB.VarInteger;

/// <summary>
/// Exposes a TON variable integer.
/// </summary>
/// <typeparam name="TSelf">The type that implements this interface.</typeparam>
/// <inheritdoc cref="ITonInteger{T}"/>
/// <seealso href="https://docs.ton.org/develop/data-formats/msg-tlb#varuinteger-n"/>
[TLBSchema("var_uint$_ {n:#} len:(#< n) value:(uint (len * 8)) = VarUInteger n")]
[TLBSchema("var_int$_ {n:#} len:(#< n) value:(int (len * 8)) = VarInteger n")]
public interface IVarInt<out TSelf, T> : ITonInteger<T>, IMinMaxValue<T>
    where TSelf : IVarInt<TSelf, T>, ITLBSchema
    where T : IBinaryInteger<T>, IMinMaxValue<T>
{
    /// <summary>
    /// The parameter 'n' in TLB schema.
    /// </summary>
    static abstract int N { get; }

    /// <summary>
    /// <para>The number of bits that can hold the length of the value.</para>
    /// <para>The parameter 'len' in TLB schema.</para>
    /// </summary>
    static abstract int Len { get; }

    /// <summary>
    /// Gets the value <c>0</c> for the type.
    /// </summary>
    static abstract TSelf Zero { get; }

    /// <summary>
    /// <para>The value of the <see cref="Len"/>.</para>
    /// <para>The number of bytes used for storing the value.</para>
    /// </summary>
    int LenValue { get; }
}