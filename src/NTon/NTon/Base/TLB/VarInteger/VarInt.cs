using System.Numerics;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Base.TLB.VarInteger;

/// <summary>
/// Represents a TON variable integer.
/// </summary>
/// <inheritdoc cref="IVarInt{TSelf, T}"/>
public abstract class VarInt<TSelf, T> : TonInteger<T>, IVarInt<TSelf, T>, ITLBSchema
    where TSelf : IParsableTonInteger<TSelf, T>, IVarInt<TSelf, T>, ITLBSchema
    where T : IBinaryInteger<T>, IMinMaxValue<T>
{
    public static int N { get; } = TSelf.N;
    public static int Len { get; }
    public static T MinValue => T.MinValue;
    public static T MaxValue { get; }
    public static TSelf Zero { get; } = T.Zero;
    public int LenValue { get; protected init; }

    /// <summary>
    /// The value of this variable integer.
    /// <para>The parameter 'value' in TLB schema.</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public override T Value
    {
        get => base.Value;
        init
        {
            if (value < MinValue || value > MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    $"Should be between {MinValue} and {MaxValue}. {value} passed."
                );
            }

            base.Value = value;
            LenValue = value.GetBytesCount();
        }
    }
    static VarInt()
    {
        int bytesCount = N - 1;

        Len = bytesCount.GetBitsCount();
        MaxValue = bytesCount >= T.MaxValue.GetByteCount()
            ? T.MaxValue
            : (T.One << (bytesCount * BitsHelper.BitsInByte)) - T.One;
    }

    /// <inheritdoc/>
    public VarInt() { }

    /// <inheritdoc/>
    /// <inheritdoc cref="Value" path="/exception"/>
    public VarInt(T value) : base(value) { }

    /// <summary>
    /// Initializes a new instance of the TON variable integer class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadUInt8(int)" path="/exception"/>
    public VarInt(ref CellSlice slice)
    {
        LenValue = slice.LoadUInt8(Len);

        if (LenValue > 0)
            Value = slice.LoadNumber<T>(LenValue * BitsHelper.BitsInByte);
    }
    public int GetPayloadSize() => Len + LenValue * BitsHelper.BitsInByte;
    public void Serialize(ref CellBuilder builder)
    {
        if (LenValue == 0)
        {
            builder.StoreUInt8(0, Len);
        }
        else
        {
            builder.StoreUInt8((byte)LenValue, Len);
            builder.StoreNumber(Value, LenValue * BitsHelper.BitsInByte);
        }
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
}