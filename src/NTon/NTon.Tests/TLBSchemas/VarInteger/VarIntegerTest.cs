using System.Numerics;
using NTon.Base.TLB.VarInteger;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests.TLBSchemas;

public abstract class VarIntegerTest<T, TValue> : TonIntegerTest<T, TValue>
    where T : TonInteger<TValue>, IVarInt<T, TValue>, IParsableTonInteger<T, TValue>, IDeserializableTLBSchema<T>
    where TValue : struct, IBinaryInteger<TValue>, IMinMaxValue<TValue>
{
    /// <summary>
    /// The value of <see cref="T.N"/>
    /// </summary>
    protected abstract int N { get; }

    /// <summary>
    /// The value of <see cref="T.Len"/>
    /// </summary>
    protected abstract int Len { get; }

    /// <summary>
    /// The value of <see cref="T.MinValue"/>
    /// </summary>
    protected abstract TValue MinValue { get; }

    /// <summary>
    /// The value of <see cref="T.MaxValue"/>
    /// </summary>
    protected abstract TValue MaxValue { get; }

    /// <summary>
    /// The byte array of serialized <see cref="T.Zero"/>.
    /// </summary>
    protected abstract byte[] ZeroPayload { get; }

    /// <summary>
    /// The value to serialize in <see cref="Cell"/>.
    /// </summary>
    protected abstract TValue CellValue { get; }

    /// <summary>
    /// The <see cref="T.Len"/> value of <see cref="CellValue"/>.
    /// </summary>
    protected abstract int CellLenValue { get; }

    /// <summary>
    /// The byte array of serialized <see cref="CellValue"/>.
    /// </summary>
    protected abstract byte[] CellPayload { get; }

    /// <summary>
    /// The number of bits of serialized <see cref="CellValue"/>.
    /// </summary>
    protected abstract int CellBitsCount { get; }

    [Fact]
    public void BitsLength()
    {
        Assert.Equal(N, T.N);
        Assert.Equal(Len, T.Len);
    }

    [Fact]
    public void OutOfRange()
    {
        Assert.Equal(MinValue, T.MinValue);
        Assert.Equal(MaxValue, T.MaxValue);

        if (TValue.MaxValue > MaxValue)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => (T)(T.MaxValue + TValue.One)
            );
        }
    }

    [Fact]
    public void ZeroInteger()
    {
        Cell cell = T.Zero.ToCell();
        Assert.Equal(T.Len, cell.BitsCount);
        Assert.Equal(ZeroPayload, cell.Payload);
    }

    [Fact]
    public void CellSerialization()
    {
        TValue value = CellValue;
        T integer = value;

        Assert.Equal(CellLenValue, integer.LenValue);
        Assert.Equal(value, integer.Value);

        Cell cell = integer.ToCell();
        Assert.Equal(CellBitsCount, cell.BitsCount);
        Assert.Equal(CellPayload, cell.Payload);

        CellSlice slice = cell.BeginParse();
        T integerCompare = slice.Load<T>();

        Assert.Equal(value, integerCompare.Value);
        Assert.Equal(integerCompare, integer);
        Assert.Equal(CellLenValue, integerCompare.LenValue);
        Assert.Equal(0, slice.BitsAvailable);
    }
}