using System.Numerics;
using System.Runtime.CompilerServices;
using NTon.TLB.Cells.Bag;
using NTon.TLB.Cells.Exotic;
using NTon.Utils;

namespace NTon.TLB.Cells;

internal readonly ref struct CellMetaData
{
    public CellType Type { get; init; }
    public bool IsExotic { get; init; }
    public bool HasHashes { get; }
    public LevelMask LevelMask { get; }
    public bool IsAugmented { get; }
    public int BitsCount { get; }
    public ReadOnlyMemory<byte> Payload { get; }
    public CellRefs Refs { get; }
    public CellHashes Hashes { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CellMetaData"/> struct from a <see cref="BoCReader"/>.
    /// </summary>
    /// <param name="reader">The BoC reader.</param>
    /// <param name="cellNumSizeBytes"><inheritdoc cref="BoC.CellNumSizeBytes" path="/summary"/></param>
    public CellMetaData(ref BoCReader reader, IList<Cell> sortedCells, int selfIndex, int cellNumSizeBytes)
    {
        // [ [001] [1] [0] [100] ] - First byte
        //     ^    ^   ^    ^
        //     |    |   |    3 bits of refs count
        //     |    |   1 bit of Special flag
        //     |    1 bit of HasHashes flag
        //     3 bits of LevelMask

        int flags = reader.ReadByte();
        int refsCount = flags & 0b111;

        if (refsCount > Cell.MaxRefs)
            throw new BoCException("Too many refs in cell.", ref reader);

        IsExotic = (flags & 0b1000) != 0;
        HasHashes = (flags & 0b10000) != 0;
        LevelMask = new(flags >> 5);

        int nibblesCount = reader.ReadByte();
        int bytesCount = (nibblesCount + 1) >> 1;

        Hashes = HasHashes ? new(ref reader, LevelMask) : default;
        Payload = reader.ReadBytes(bytesCount);

        InlineArray4<Cell> refs = new();

        for (int i = 0; i < refsCount; i++)
        {
            int refIndex = reader.ReadInt32(cellNumSizeBytes);

            if (refIndex < selfIndex)
            {
                throw new BoCException(
                    $"Reference index ({refIndex}) cannot be less than parent cell index ({selfIndex}).",
                    ref reader
                );
            }

            if (selfIndex == refIndex)
                throw new BoCException($"Recursive reference found. Cell index: {selfIndex}.", ref reader);

            if (refIndex >= sortedCells.Count)
            {
                throw new BoCException(
                    $"Reference index ({refIndex}) greater than the total number of cells ({sortedCells.Count}).",
                    ref reader
                );
            }

            refs[i] = sortedCells[refIndex];
        }

        Refs = new(refs, refsCount);
        BitsCount = nibblesCount * 4;

        ReadOnlySpan<byte> payloadSpan = Payload.Span;

        if ((nibblesCount & 1) != 0)
        {
            uint lastByte = payloadSpan[^1];

            if (lastByte == 0)
                throw new BoCException("The last byte in an augmented cell can't be zero.", ref reader);

            BitsCount += 3 - BitOperations.TrailingZeroCount(lastByte);
            IsAugmented = true;
        }

        if (BitsCount > Cell.MaxBitsCount)
        {
            throw new BoCException(
                $"Too many bits found ({BitsCount}), no more than {Cell.MaxBitsCount} are allowed.",
                ref reader
            );
        }

        if (IsExotic)
        {
            if (BitsCount < BitsHelper.BitsInByte)
                throw new BoCException("An exotic cell should have a payload.", ref reader);

            Type = (CellType)payloadSpan[0];

            bool checkResult = Type switch
            {
                CellType.Pruned => PrunedCell.IsCorrect(payloadSpan, BitsCount, Refs.Count),
                CellType.MerkleProof => MerkleProofCell.IsCorrect(payloadSpan, BitsCount, Refs.Count),
                CellType.MerkleUpdate => MerkleUpdateCell.IsCorrect(payloadSpan, BitsCount, Refs.Count),
                CellType.Library => LibraryCell.IsCorrect(payloadSpan, BitsCount, Refs.Count),
                _ => throw new BoCException($"Unknown exotic cell type '{Type}'.", ref reader)
            };

            if (!checkResult)
                throw new BoCException($"A '{Type}' cell has an invalid structure.", ref reader);
        }
        else
        {
            Type = CellType.Ordinary;
        }
    }
    public static int SkipCell(ref BoCReader reader, int cellNumSizeBytes)
    {
        int flags = reader.ReadByte();
        int refsCount = flags & 0b111;
        int bytesCount = (reader.ReadByte() + 1) >> 1;
        int hashesCount = 0;

        if ((flags & 0b10000) != 0)
            hashesCount = LevelMask.GetHashesCount(flags >> 5) * CellHashes.EntrySize;

        reader.Position +=
            // descriptors read already
            hashesCount + // hashes if exist
            bytesCount + // payload
            refsCount * cellNumSizeBytes; // refs

        return reader.Position;
    }
}