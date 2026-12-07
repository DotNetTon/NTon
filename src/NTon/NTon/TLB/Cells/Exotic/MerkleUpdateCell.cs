namespace NTon.TLB.Cells.Exotic;

/// <seealso href="https://docs.ton.org/foundations/serialization/merkle-update"/>
public class MerkleUpdateCell : Cell
{
    public override CellType Type => CellType.MerkleUpdate;
    public override bool IsExotic => true;

    /// <inheritdoc/>
    public MerkleUpdateCell(ReadOnlyMemory<byte> payload, ReadOnlySpan<Cell> refs = default, int? bitsCount = null)
        : base(payload, refs, bitsCount)
    {
        ReadOnlySpan<byte> payloadSpan = payload.Span;

        if ((CellType)payloadSpan[0] != CellType.MerkleUpdate || !IsCorrect(payloadSpan, BitsCount, Refs.Count))
            throw new ArgumentException($"{nameof(CellType.MerkleUpdate)} cell content isn't correct.");
    }

    /// <inheritdoc/>
    internal MerkleUpdateCell(ref CellBuilder builder) : base(ref builder) { }

    /// <inheritdoc/>
    internal MerkleUpdateCell(CellMetaData cellInfo) : base(cellInfo) { }
    public static bool IsCorrect(ReadOnlySpan<byte> payload, int bitsCount, int refsCount)
        => refsCount == 2 && bitsCount == 552;
}