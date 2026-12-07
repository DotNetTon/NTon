using System.Security.Cryptography;
using NTon.Base.TLB;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Tests.TLBSchemas;

public class SnakeDataTest
{
    [Fact]
    public void EmptyData()
    {
        SnakeData snakeData = new(string.Empty);
        Cell cell = snakeData.ToCell();

        Assert.Equal(string.Empty, cell.Load<SnakeData>().Text);
        Assert.True(cell.Payload.Span.SequenceEqual([]));
        Assert.Equal(0, cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
    }

    [Fact]
    public void ShortData()
    {
        string value = "1234567890";
        byte[] bytes = SnakeData.DefaultEncoding.GetBytes(value);

        SnakeData snakeData = new(value);
        ReadOnlyMemory<byte> bocBytes = snakeData.ToCell().ToBoC().ToBytes();
        Cell cell = Cell.FromBoC(bocBytes);

        Assert.Equal(value, cell.Load<SnakeData>().Text);
        Assert.True(cell.Payload.Span.SequenceEqual(bytes));
        Assert.Equal(bytes.Length * BitsHelper.BitsInByte, cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
    }

    [Fact]
    public void LongData()
    {
        string value = string.Concat(Enumerable.Repeat("1234567890", 30));
        byte[] bytes = SnakeData.DefaultEncoding.GetBytes(value);
        Cell AssertFulfilledRef(Cell cell, int index)
        {
            Span<byte> payload = bytes.AsSpan(Cell.MaxBytesCount * index, Cell.MaxBytesCount);

            Assert.True(cell.Payload.Span.SequenceEqual(payload));
            Assert.Equal(Cell.MaxBytesCount * BitsHelper.BitsInByte, cell.BitsCount);
            Assert.Equal(1, cell.Refs.Count);

            return cell.Refs[0];
        }

        SnakeData snakeData = new(value);
        ReadOnlyMemory<byte> bocBytes = snakeData.ToCell().ToBoC().ToBytes();
        Cell cell = Cell.FromBoC(bocBytes);

        Assert.Equal(value, cell.Load<SnakeData>().Text);

        cell = AssertFulfilledRef(cell, 0);
        cell = AssertFulfilledRef(cell, 1);

        Span<byte> payload = bytes.AsSpan(Cell.MaxBytesCount * 2);
        Assert.True(cell.Payload.Span.SequenceEqual(payload));
        Assert.Equal(payload.Length * BitsHelper.BitsInByte, cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
    }

    [Fact]
    public void TailCellIsNotEmpty()
    {
        string value = string.Concat(Enumerable.Repeat("1234567890", 10));
        byte[] fillData = RandomNumberGenerator.GetBytes(Cell.MaxBytesCount - 10);
        int bytesLength = SnakeData.DefaultEncoding.GetByteCount(value);
        int fillDataBitsCount = fillData.Length * BitsHelper.BitsInByte - 5;
        int firstCellBitsCount = Cell.MaxBytesCount * BitsHelper.BitsInByte + fillDataBitsCount % BitsHelper.BitsInByte;
        int secondCellBitsCount = fillDataBitsCount + bytesLength * BitsHelper.BitsInByte - firstCellBitsCount;
        SnakeData snakeData = new(value);
        CellBuilder builder = Cell.BeginCell();
        builder.StoreBytes(fillData, fillDataBitsCount);
        builder.StoreSchema(snakeData);

        Cell cell = builder.EndCell();
        CellSlice slice = cell.BeginParse();
        slice.SkipBits(fillDataBitsCount);
        string compareValue = slice.Load<SnakeData>().Text;

        slice.EndParse();

        Assert.Equal(value, compareValue);
        Assert.Equal(firstCellBitsCount, cell.BitsCount);
        Assert.Equal(1, cell.Refs.Count);

        cell = cell.Refs[0];
        Assert.Equal(secondCellBitsCount, cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
    }

    [Fact]
    public void TailCellIsFull()
    {
        string value = "1234567890";
        byte[] bytes = SnakeData.DefaultEncoding.GetBytes(value);
        byte[] fillData = RandomNumberGenerator.GetBytes(Cell.MaxBytesCount);
        SnakeData snakeData = new(value);
        CellBuilder builder = Cell.BeginCell();
        builder.StoreBytes(fillData);
        builder.StoreSchema(snakeData);

        Cell cell = builder.EndCell();
        CellSlice slice = cell.BeginParse();
        slice.SkipBits(cell.BitsCount);
        string compareValue = slice.Load<SnakeData>().Text;

        Assert.Equal(value, compareValue);
        Assert.Equal(Cell.MaxBytesCount * BitsHelper.BitsInByte, cell.BitsCount);
        Assert.Equal(1, cell.Refs.Count);

        cell = cell.Refs[0];
        Assert.True(cell.Payload.Span.SequenceEqual(bytes));
        Assert.Equal(bytes.Length * BitsHelper.BitsInByte, cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
    }
}