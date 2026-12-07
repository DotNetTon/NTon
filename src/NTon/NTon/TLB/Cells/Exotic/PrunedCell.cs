using System.Buffers.Binary;

namespace NTon.TLB.Cells.Exotic;

/// <summary>
/// Pruned branches are Cells that represent deleted subtrees of Cells.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/serialization/pruned"/>
public class PrunedCell : Cell
{
    public override CellType Type => CellType.Pruned;
    public override bool IsExotic => true;

    /// <inheritdoc/>
    public PrunedCell(ReadOnlyMemory<byte> payload, ReadOnlySpan<Cell> refs = default, int? bitsCount = null)
        : base(payload, refs, bitsCount)
    {
        ReadOnlySpan<byte> payloadSpan = payload.Span;

        if ((CellType)payloadSpan[0] != CellType.Pruned || !IsCorrect(payloadSpan, BitsCount, Refs.Count))
            throw new ArgumentException($"{nameof(CellType.Pruned)} cell content isn't correct.");
    }

    /// <inheritdoc/>
    internal PrunedCell(ref CellBuilder builder) : base(ref builder) { }

    /// <inheritdoc/>
    internal PrunedCell(CellMetaData cellInfo) : base(cellInfo) { }
    public override short GetDepth(LevelMask levelMask = default)
    {
        int hashIndex = LevelMask.Apply(levelMask).HashIndex;

        if (hashIndex != LevelMask.HashIndex)
        {
            int offset = 2 + Hash.BytesSize * LevelMask.HashIndex + hashIndex * DepthSize;

            return BinaryPrimitives.ReadInt16BigEndian(Payload.Slice(offset, DepthSize).Span);
        }

        return GetDepthByIndex(0);
    }
    public override Hash GetHash(LevelMask levelMask = default)
    {
        int hashIndex = LevelMask.Apply(levelMask).HashIndex;

        if (hashIndex != LevelMask.HashIndex)
        {
            int offset = 2 + hashIndex * Hash.BytesSize;
            int length = 2 + (hashIndex + 1) * Hash.BytesSize;

            return new(Payload.Slice(offset, Hash.BytesSize));
        }

        return GetHashByIndex(0);
    }
    public override CellSlice BeginParse(CellSliceContext? context = null)
        => throw new InvalidOperationException($"Can't parse '{nameof(CellType.Pruned)}' cell.");
    public static bool IsCorrect(ReadOnlySpan<byte> payload, int bitsCount, int refsCount)
    {
        if (refsCount != 0 || bitsCount < 16)
            return false;

        LevelMask levelMask = new(payload[1]);
        int hashesCount = levelMask.Apply(levelMask.Level - 1).HashesCount;

        return
            levelMask.Level is >= 0 and <= 3 &&
            bitsCount >= 16 + (256 + 16) * hashesCount;
    }
    public static PrunedCell FromHash(Hash hash, LevelMask levelMask, short depth = 0)
    {
        byte[] data = new byte[36];
        data[0] = (byte)CellType.Pruned;
        data[1] = (byte)levelMask.Mask;

        hash.AsSpan().CopyTo(data.AsSpan(2));
        BinaryPrimitives.WriteInt16BigEndian(data.AsSpan(34), depth);

        return new(data) { LevelMask = levelMask };
    }
}