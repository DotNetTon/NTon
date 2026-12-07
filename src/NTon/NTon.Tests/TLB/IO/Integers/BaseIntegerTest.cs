using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;
using Xunit.Sdk;

namespace NTon.Tests.CellsTest.IO;

public abstract class BaseIntegerTest<T>
    where T : IBinaryInteger<T>, IMinMaxValue<T>
{
    private readonly int _maxBitsCount = T.Zero.GetByteCount() * BitsHelper.BitsInByte;
    public static IEnumerable<object[]> GetTestData(
        string value,
        string bytes,
        int bitsCount,
        int skipCount
    )
    {
        return [[
            T.Parse(value, NumberStyles.Integer, null),
            Convert.FromHexString(bytes),
            bitsCount,
            skipCount
        ]];
    }

    protected abstract void StoreFunc(ref CellBuilder builder, T value, int bitsCount);
    protected abstract T LoadFunc(ref CellSlice slice, int bitsCount);
    protected abstract T PreloadFunc(ref CellSlice slice, int bitsCount);

    [Fact]
    public void ConstraintsWrite()
    {
        CellBuilder builder = Cell.BeginCell();

        ConstraintsWriteCallback<ArgumentOutOfRangeException>(
            ref builder,
            -1,
            $"Must be between 1 and {_maxBitsCount}. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was -1."
        );
        ConstraintsWriteCallback<ArgumentOutOfRangeException>(
            ref builder,
            0,
            $"Must be between 1 and {_maxBitsCount}. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was 0."
        );
        ConstraintsWriteCallback<ArgumentOutOfRangeException>(
            ref builder,
            _maxBitsCount + 1,
            $"Must be between 1 and {_maxBitsCount}. (Parameter 'bitsCount'){Environment.NewLine}" +
            $"Actual value was {_maxBitsCount + 1}."
        );

        builder = Cell.BeginCell(new byte[1], bitsCount: 1);

        ConstraintsWriteCallback<CellBuilderException>(
            ref builder,
            2,
            "Not enough data. 1 bits are available from the 2 bits requested."
        );
        ConstraintsWriteCallback<CellBuilderException>(
            ref builder,
            _maxBitsCount,
            $"Not enough data. 1 bits are available from the {_maxBitsCount} bits requested."
        );

        builder.EndCell();

        ConstraintsWriteCallback<CellBuilderException>(
            ref builder,
            1,
            "The cell has already been built. Data storing is not possible."
        );
        ConstraintsWriteCallback<CellBuilderException>(
            ref builder,
            _maxBitsCount,
            "The cell has already been built. Data storing is not possible."
        );
    }

    [Fact]
    public void ConstraintsRead()
    {
        byte[] data = RandomNumberGenerator.GetBytes(BitsHelper.BytesInInt256);
        CellSlice slice = Cell.BeginParse(data);

        ConstraintsReadCallback<ArgumentOutOfRangeException>(
            ref slice,
            -1,
            $"Must be between 1 and {_maxBitsCount}. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was -1."
        );
        ConstraintsReadCallback<ArgumentOutOfRangeException>(
            ref slice,
            0,
            $"Must be between 1 and {_maxBitsCount}. (Parameter 'bitsCount'){Environment.NewLine}" +
            "Actual value was 0."
        );
        ConstraintsReadCallback<ArgumentOutOfRangeException>(
            ref slice,
            _maxBitsCount + 1,
            $"Must be between 1 and {_maxBitsCount}. (Parameter 'bitsCount'){Environment.NewLine}" +
            $"Actual value was {_maxBitsCount + 1}."
        );

        slice = Cell.BeginParse([]);

        ConstraintsReadCallback<CellSliceException>(
            ref slice,
            1,
            "Not enough data. 0 bits are available from the 1 bits requested."
        );
        ConstraintsReadCallback<CellSliceException>(
            ref slice,
            _maxBitsCount,
            $"Not enough data. 0 bits are available from the {_maxBitsCount} bits requested."
        );
    }
    protected void FullNumber(T value, byte[] compareData, int _1, int _2)
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        StoreFunc(ref builder, value, _maxBitsCount);
        AssertStore(ref builder, _maxBitsCount);

        CellSlice slice = AssertData(ref builder, compareData);

        // read
        Assert.Equal(value, LoadFunc(ref slice, _maxBitsCount));
        AssertLoad(slice, _maxBitsCount);

        slice.EndParse();
    }
    public virtual void ShiftedFull(T value, byte[] compareData, int _, int skipCount)
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        builder.StoreBits(true, skipCount);
        StoreFunc(ref builder, value, _maxBitsCount);
        AssertStore(ref builder, skipCount + _maxBitsCount);

        CellSlice slice = AssertData(ref builder, compareData);
        slice.SkipBits(skipCount);

        // read
        Assert.Equal(value, LoadFunc(ref slice, _maxBitsCount));
        AssertLoad(slice, skipCount + _maxBitsCount);

        slice.EndParse();
    }
    public virtual void OneByte(T value, byte[] compareData, int _1, int _2)
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        StoreFunc(ref builder, value, BitsHelper.BitsInByte);
        AssertStore(ref builder, BitsHelper.BitsInByte);

        CellSlice slice = AssertData(ref builder, compareData);

        // read
        Assert.Equal(value, LoadFunc(ref slice, BitsHelper.BitsInByte));
        AssertLoad(slice, BitsHelper.BitsInByte);

        slice.EndParse();
    }

    public virtual void Partial(T value, byte[] compareData, int bitsCount, int _)
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        StoreFunc(ref builder, value, bitsCount);
        AssertStore(ref builder, bitsCount);

        CellSlice slice = AssertData(ref builder, compareData);

        // read
        Assert.Equal(value, LoadFunc(ref slice, bitsCount));
        AssertLoad(slice, bitsCount);

        slice.EndParse();
    }
    public virtual void ShiftedPartial(T value, byte[] compareData, int bitsCount, int skipCount)
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        builder.StoreBits(true, skipCount);
        StoreFunc(ref builder, value, bitsCount);
        AssertStore(ref builder, bitsCount + skipCount);

        CellSlice slice = AssertData(ref builder, compareData);
        slice.SkipBits(skipCount);

        // read
        Assert.Equal(value, LoadFunc(ref slice, bitsCount));
        AssertLoad(slice, bitsCount + skipCount);

        slice.EndParse();
    }
    public virtual void Preload(T value, byte[] _, int bitsCount, int skipCount)
    {
        CellBuilder builder = Cell.BeginCell();

        // write
        builder.StoreBits(true, skipCount);
        StoreFunc(ref builder, value, bitsCount);
        AssertStore(ref builder, bitsCount + skipCount);

        CellSlice slice = builder.ToSlice();
        slice.SkipBits(skipCount);

        T c = PreloadFunc(ref slice, bitsCount);
        Assert.Equal(value, c);
        AssertLoad(slice, skipCount, bitsCount);

        try
        {
            slice.EndParse();
            ThrowsException.ForNoException(typeof(CellSliceException));
        }
        catch (CellSliceException ex)
        {
            Assert.Equal($"Cell payload not fully parsed. {bitsCount} bits left.", ex.Message);
        }
    }
    private void ConstraintsWriteCallback<TException>(
        ref CellBuilder builder,
        int bitsCount,
        string exceptionMessage
    ) where TException : Exception
    {
        try
        {
            StoreFunc(ref builder, T.MaxValue, bitsCount);
            ThrowsException.ForNoException(typeof(TException));
        }
        catch (TException ex)
        {
            Assert.Equal(exceptionMessage, ex.Message);
        }
    }
    private void ConstraintsReadCallback<TException>(
        ref CellSlice slice,
        int bitsCount,
        string exceptionMessage
    ) where TException : Exception
    {
        try
        {
            LoadFunc(ref slice, bitsCount);
            ThrowsException.ForNoException(typeof(TException));
        }
        catch (TException ex)
        {
            Assert.Equal(exceptionMessage, ex.Message);
        }
    }
    private static void AssertStore(ref CellBuilder builder, int bitsStored)
    {
        int bytesCount = bitsStored / BitsHelper.BitsInByte;
        int bitsLeft = bitsStored % BitsHelper.BitsInByte;

        Assert.Equal(bytesCount, builder.ByteIndex);
        Assert.Equal(bitsLeft, builder.BitIndex);
        Assert.Equal(builder.BitsLength - bitsStored, builder.BitsAvailable);
        Assert.Equal(bitsStored, builder.BitsUsed);
        Assert.Equal(bitsLeft != 0, builder.BitsAreShifted);
    }
    private static CellSlice AssertData(ref CellBuilder builder, byte[] compareData)
    {
        Cell cell = builder.EndCell();

        Assert.Equal(compareData, cell.Payload);

        return cell.BeginParse();
    }
    private static void AssertLoad(CellSlice slice, int bitsLoaded, int bitsAvailable = 0)
    {
        int bytesCount = bitsLoaded / BitsHelper.BitsInByte;
        int bitsLeft = bitsLoaded % BitsHelper.BitsInByte;

        Assert.Equal(bytesCount, slice.ByteIndex);
        Assert.Equal(bitsAvailable, slice.BitsAvailable);
        Assert.Equal(bitsLeft, slice.BitIndex);
        Assert.Equal(bitsLoaded, slice.BitsUsed);
        Assert.Equal(bitsLeft != 0, slice.BitsAreShifted);
    }
}