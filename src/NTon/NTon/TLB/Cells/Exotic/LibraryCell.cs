using NTon.Utils;

namespace NTon.TLB.Cells.Exotic;

/// <summary>
/// Library reference cells are used for using libraries in smart contracts.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/serialization/library"/>
public class LibraryCell : Cell
{
    private const int PayloadSizeBits = 8 + 256;
    private const int PayloadSizeBytes = PayloadSizeBits / BitsHelper.BitsInByte;
    public override CellType Type => CellType.Library;
    public override bool IsExotic => true;

    /// <inheritdoc/>
    public LibraryCell(ReadOnlyMemory<byte> payload, ReadOnlySpan<Cell> refs = default, int? bitsCount = null)
        : base(payload, refs, bitsCount)
    {
        ReadOnlySpan<byte> payloadSpan = payload.Span;

        if ((CellType)payloadSpan[0] != CellType.Library || !IsCorrect(payloadSpan, BitsCount, Refs.Count))
            throw new ArgumentException($"{nameof(CellType.Library)} cell content isn't correct.");
    }

    /// <inheritdoc/>
    internal LibraryCell(ref CellBuilder builder) : base(ref builder) { }

    /// <inheritdoc/>
    internal LibraryCell(CellMetaData cellInfo) : base(cellInfo) { }
    public Hash GetLibraryHash() => new(Payload.Slice(1, Hash.BytesSize));
    public static bool IsCorrect(ReadOnlySpan<byte> payload, int bitsCount, int refsCount)
        => refsCount == 0 && bitsCount == PayloadSizeBits;
    public static LibraryCell FromCell(Cell cell)
    {
        if (cell.Type == CellType.Library)
            throw new ArgumentException("Library cell can't be converted to Library cell.");

        byte[] payload = new byte[PayloadSizeBytes];
        payload[0] = (byte)CellType.Library;
        cell.GetHash().Bytes.CopyTo(payload.AsMemory(1));

        return new(payload, bitsCount: PayloadSizeBits);
    }
}