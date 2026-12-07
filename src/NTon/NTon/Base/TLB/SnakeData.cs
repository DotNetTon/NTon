using System.Text;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Base.TLB;

/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0064-token-data-standard.md#data-serialization"/>
[TLBSchema("tail#_ {bn:#} b:(bits bn) = SnakeData ~0")]
[TLBSchema("cons#_ {bn:#} {n:#} b:(bits bn) next:^(SnakeData ~n) = SnakeData ~(n + 1)")]
public record SnakeData : TLBSchema, IDeserializableTLBSchema<SnakeData>
{
    public const int MaxBitsChunkSize = Cell.MaxBytesCount * BitsHelper.BitsInByte;
    public const int MaxBytesChunkSize = Cell.MaxBytesCount;

    /// <summary>
    /// The default encoding for string data of this schema.
    /// </summary>
    public static Encoding DefaultEncoding { get; } = Encoding.UTF8;
    public Encoding Encoding { get; init; } = DefaultEncoding;
    public string Text { get; init; } = string.Empty;

    /// <inheritdoc/>
    public SnakeData() { }
    public SnakeData(string text, Encoding? encoding = null)
    {
        Text = text;

        if (encoding is not null)
            Encoding = encoding;
    }

    /// <inheritdoc/>
    public SnakeData(ref CellSlice slice) : base(ref slice) => Text = Load(ref slice, Encoding);
    public override void Serialize(ref CellBuilder builder) => Store(ref builder, Text, Encoding);
    public static int CalculateLength(Cell cell)
    {
        int bytesCount = GetBytesCount(cell);

        while (cell.Refs.Count > 0)
        {
            cell = cell.Refs[0];
            bytesCount += GetBytesCount(cell);
        }

        return bytesCount;
    }
    public static int CalculateLength(ref CellSlice slice)
    {
        int bytesCount = GetBytesCount(ref slice);

        if (slice.RefsAvailable > 0)
            bytesCount += CalculateLength(slice.PreloadRef());

        return bytesCount;
    }
    public static void LoadTo(Cell cell, Span<byte> buffer)
    {
        int bytesCount = GetBytesCount(cell);
        int written = bytesCount;

        cell.Payload.Span[..bytesCount].CopyTo(buffer);

        while (cell.Refs.Count > 0)
        {
            cell = cell.Refs[0];
            bytesCount = GetBytesCount(cell);
            cell.Payload.Span[..bytesCount].CopyTo(buffer.Slice(written, bytesCount));
        }
    }
    public static CellBuilder Store(ref CellBuilder builder, Span<byte> data)
    {
        if (data.Length == 0)
            return builder;

        int bytesAvailable = builder.BytesAvailable;

        if (bytesAvailable > 0)
        {
            int tailLength = Math.Min(bytesAvailable, data.Length);

            builder.StoreBytes(data[..tailLength]);
            data = data[tailLength..];
        }

        if (data.Length > 0)
        {
            int cellsCount = Math.DivRem(data.Length, MaxBytesChunkSize, out int tailLength);
            byte[] refsPayload = data.ToArray();
            int offset = data.Length - tailLength;
            Cell[] refsBuffer = new Cell[cellsCount];
            int bitsCount = MaxBitsChunkSize;
            Cell headCell = null!;
            ReadOnlySpan<Cell> cellRefs = ReadOnlySpan<Cell>.Empty;

            if (tailLength > 0)
            {
                cellsCount++;
                bitsCount = tailLength * BitsHelper.BitsInByte;
            }

            for (int i = 0, headCellIndex = cellsCount - 1; i < cellsCount; i++)
            {
                ReadOnlyMemory<byte> payload = new(refsPayload, offset, tailLength);
                headCell = new Cell(payload, cellRefs, bitsCount);
                tailLength = MaxBytesChunkSize;
                offset -= tailLength;
                bitsCount = MaxBitsChunkSize;

                if (i < headCellIndex)
                {
                    refsBuffer[i] = headCell;
                    cellRefs = new(refsBuffer, i, 1);
                }
            }

            builder.StoreRef(headCell);
        }

        return builder;
    }
    public static string Load(ref CellSlice slice, Encoding? encoding = null)
    {
        encoding ??= DefaultEncoding;

        string data = string.Empty;
        int bitsAvailable = slice.BitsAvailable;

        if (bitsAvailable > 0)
        {
            if (bitsAvailable % BitsHelper.BitsInByte != 0)
            {
                throw new CellSliceException(
                    $"Snake data bytes are not a multiple of 8. {bitsAvailable} bits available.",
                    ref slice
                );
            }

            data = slice.LoadString(bitsAvailable, encoding);
        }

        if (slice.RefsAvailable > 0)
        {
            StringBuilder sb = new(data);

            while (slice.RefsAvailable > 0)
            {
                Cell cell = slice.LoadRef();
                slice.EndParse();
                slice = cell.BeginParse();
                bitsAvailable = slice.BitsAvailable;

                if (bitsAvailable > 0)
                {
                    if (bitsAvailable % BitsHelper.BitsInByte != 0)
                    {
                        throw new CellSliceException(
                            $"Snake data bytes are not a multiple of 8. {bitsAvailable} bits available.",
                            ref slice
                        );
                    }

                    sb.Append(slice.LoadString(slice.BitsAvailable, encoding));
                }
            }

            slice.EndParse();
            data = sb.ToString();
        }

        return data;
    }
    public static CellBuilder Store(ref CellBuilder builder, string value, Encoding? encoding = null)
    {
        if (value.Length == 0)
            return builder;

        encoding ??= DefaultEncoding;

        Encoder encoder = encoding.GetEncoder();
        ReadOnlySpan<char> chars = value;
        int bytesCount = encoding.GetByteCount(chars);
        int bytesAvailable = builder.BytesAvailable;
        int bytesUsed = 0, charsUsed = 0;
        bool completed = false;

        if (bytesAvailable > 0)
        {
            int tailLength = Math.Min(builder.BytesAvailable, bytesCount);
            Span<byte> buffer = stackalloc byte[tailLength];

            encoder.Convert(chars, buffer, false, out charsUsed, out bytesUsed, out completed);
            builder.StoreBytes(buffer);
        }

        if (!completed)
        {
            bytesCount -= bytesUsed;
            chars = chars[charsUsed..];

            int cellsCount = Math.DivRem(bytesCount, MaxBytesChunkSize, out int payloadLength);
            byte[] refsPayload = new byte[bytesCount];
            int offset = bytesCount - payloadLength;
            Cell[] refsBuffer = new Cell[cellsCount];
            int bitsCount = MaxBitsChunkSize;
            Cell headCell = null!;
            ReadOnlySpan<Cell> cellRefs = ReadOnlySpan<Cell>.Empty;

            if (payloadLength > 0)
            {
                cellsCount++;
                bitsCount = payloadLength * BitsHelper.BitsInByte;
            }

            encoder.Convert(chars, refsPayload, false, out charsUsed, out bytesUsed, out completed);

            for (int i = 0, headCellIndex = cellsCount - 1; i < cellsCount; i++)
            {
                ReadOnlyMemory<byte> payload = new(refsPayload, offset, payloadLength);
                headCell = new Cell(payload, cellRefs, bitsCount);
                payloadLength = MaxBytesChunkSize;
                offset -= payloadLength;
                bitsCount = MaxBitsChunkSize;

                if (i < headCellIndex)
                {
                    refsBuffer[i] = headCell;
                    cellRefs = new(refsBuffer, i, 1);
                }
            }

            builder.StoreRef(headCell);
        }

        return builder;
    }
    public static SnakeData Deserialize(ref CellSlice slice) => new(ref slice);
    private static int GetBytesCount(Cell cell)
    {
        int bytesCount = Math.DivRem(cell.BitsCount, BitsHelper.BitsInByte, out int bitsLeft);

        if (bitsLeft > 0)
        {
            CellSlice slice = cell.BeginParse();

            throw new CellSliceException(
                $"Snake data bytes are not a multiple of 8. {cell.BitsCount} bits available.",
                ref slice
            );
        }

        return bytesCount;
    }
    private static int GetBytesCount(ref CellSlice slice)
    {
        int bytesCount = Math.DivRem(slice.BitsAvailable, BitsHelper.BitsInByte, out int bitsLeft);

        if (bitsLeft > 0)
        {
            throw new CellSliceException(
                $"Snake data bytes are not a multiple of 8. {slice.BitsAvailable} bits available.",
                ref slice
            );
        }

        return bytesCount;
    }
}