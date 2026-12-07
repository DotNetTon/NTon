using System.Buffers.Binary;

namespace NTon.TLB.Cells.Exotic;

/// <summary>
/// Merkle Proof cells are used to verify that a portion of the Cell tree data belongs to the full tree.
/// This design allows the verifier to not store the whole content of the tree,
/// while still being able to verify the content by root hash.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/serialization/merkle"/>
public class MerkleProofCell : Cell
{
    private const int ExpectedBitsCount = 280;
    public override CellType Type => CellType.MerkleProof;
    public override bool IsExotic => true;

    /// <inheritdoc/>
    public MerkleProofCell(ReadOnlyMemory<byte> payload, ReadOnlySpan<Cell> refs = default, int? bitsCount = null)
        : base(payload, refs, bitsCount)
    {
        ReadOnlySpan<byte> payloadSpan = payload.Span;

        if ((CellType)payloadSpan[0] != CellType.MerkleProof || !IsCorrect(payloadSpan, BitsCount, Refs.Count))
            throw new ArgumentException($"{nameof(CellType.MerkleProof)} cell content isn't correct.");
    }

    /// <inheritdoc/>
    internal MerkleProofCell(ref CellBuilder builder) : base(ref builder) { }

    /// <inheritdoc/>
    internal MerkleProofCell(CellMetaData cellInfo) : base(cellInfo) { }
    public bool Verify()
    {
        Hash proofHash = new(Payload.Slice(1, Hash.BytesSize));
        short proofDepth = BinaryPrimitives.ReadInt16BigEndian(Payload.Slice(1 + Hash.BytesSize, DepthSize).Span);
        Cell cell = Refs[0];

        return proofHash.Equals(cell.GetHash()) && proofDepth == cell.GetDepth();
    }
    public override CellSlice BeginParse(CellSliceContext? context = null) => Refs[0].BeginParse(context);
    public static bool IsCorrect(ReadOnlySpan<byte> payload, int bitsCount, int refsCount)
        => refsCount == 1 && bitsCount == ExpectedBitsCount;
    public static MerkleProofCell FromCell(Cell cell)
    {
        byte[] data = new byte[35];
        Span<byte> dataSpan = data;

        dataSpan[0] = (byte)CellType.MerkleProof;
        cell.GetHash().AsSpan().CopyTo(dataSpan[1..]);
        BinaryPrimitives.WriteInt16BigEndian(dataSpan[33..], cell.GetDepth());

        return new(data, [cell], ExpectedBitsCount);
    }
}