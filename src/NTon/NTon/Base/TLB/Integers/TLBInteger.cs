using System.Numerics;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a <see cref="ITLBSchema"/> wrapper for native integers.
/// </summary>
/// <inheritdoc cref="ITLBInteger{T}"/>
public abstract class TLBInteger<T> : TonInteger<T>, ITLBInteger<T>, IEquatable<TLBInteger<T>>
    where T : IBinaryInteger<T>, IMinMaxValue<T>
{
    public static int BitsCount { get; }
    public static int BytesCount { get; }

    /// <inheritdoc cref="_bits"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public int Bits
    {
        get => _bits;
        init
        {
            if (value <= 0 || value > BitsCount)
                throw new ArgumentOutOfRangeException(nameof(Bits), value, $"Must be between 1 and {Bits}.");

            _bits = value;
        }
    }

    /// <summary>
    /// The number of bits of this <see cref="ITonInteger{T}.Value"/>.
    /// </summary>
    private readonly int _bits = BitsCount;
    static TLBInteger() => (BitsCount, BytesCount) = IntegerExtension<T>.GetSizes();

    /// <summary>
    /// Initializes a new instance of the TL-B integer from zero value and <see cref="BitsCount">default</see> number of bits.
    /// </summary>
    public TLBInteger() { }

    /// <summary>
    /// Initializes a new instance of the TL-B integer from a value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <inheritdoc cref="Bits" path="/exception"/>
    public TLBInteger(T value)
    {
        Bits = BitsCount;
        Value = value;
    }

    /// <param name="bits">The number of bits of the <paramref name="value"/>.</param>
    /// <inheritdoc cref="TLBInteger{T}"/>
    public TLBInteger(T value, int bits)
    {
        Bits = bits;
        Value = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TLBInteger{T}"/> class from data from the <see cref="CellSlice"/>.
    /// <para>
    /// If a cell slice has <see cref="ICellStream.BitsAvailable">available bits</see> less than <see cref="BitsCount"/>,
    /// the available number of bits will be read.
    /// </para>
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadNumber{T}(int)" path="/exception"/>
    public TLBInteger(ref CellSlice slice)
    {
        Bits = Math.Min(slice.BitsAvailable, BitsCount);
        Value = slice.LoadNumber<T>(Bits);
    }
    public int GetPayloadSize() => BitsCount;
    public void Serialize(ref CellBuilder builder) => builder.StoreNumber(Value, Bits);
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public bool Equals(TLBInteger<T>? other) => other is not null && other.Value == Value;
}