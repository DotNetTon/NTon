using NTon.Utils;

namespace NTon.TLB.Cells.Bag;

internal readonly struct CompressedBoCCell
{
    private const int MaxLengthBits = 1024;
    public int Index { get; }
    public int RefsCount { get; }
    public bool IsSpecial { get; }
    public bool IsDepthBalance { get; }
    public bool IsDataSmall { get; }
    public int LevelMask { get; }
    public int DataLength
    {
        get;
        private init
        {
            PrefixLength = value % BitsHelper.BitsInByte;
            field = value - PrefixLength;
        }
    }
    public int PrefixLength { get; private init; }

    public CompressedBoCCell(int index, ref CompressedBoCReader reader)
    {
        Index = index;

        int descriptor1 = reader.ReadByte();
        int cellType = descriptor1 >> 4;
        int refsCount = descriptor1 & 0x0F;

        if (refsCount > Cell.MaxRefs)
            throw new BoCException("Invalid cell refs count", ref reader);

        if (cellType != 9)
        {
            // is special?
            if (cellType > 0)
            {
                IsSpecial = true;
                int levelMask = LevelMask = cellType - 1;

                if (levelMask > 0)
                {
                    switch (refsCount)
                    {
                        case > 1:
                            throw new BoCException("Pruned branch cannot have references", ref reader);
                        case 1:
                            RefsCount = 0;
                            break;
                        default:
                            DataLength = 272 * int.PopCount(levelMask);
                            break;
                    }

                    return;
                }
            }

            int descriptor2 = reader.ReadByte();
            int dataLength = descriptor2 & 0x7F;

            if ((descriptor2 & 0x80) == 0)
            {
                if (dataLength != 0)
                    dataLength *= BitsHelper.BitsInByte;
                else
                    dataLength = MaxLengthBits;
            }
            else
            {
                IsDataSmall = true;
            }

            // Validate cell data length
            if (dataLength > MaxLengthBits)
                throw new BoCException("Invalid cell data length", ref reader);

            RefsCount = refsCount;
            DataLength = dataLength;
        }
        else
        {
            IsDepthBalance = true;
            RefsCount = refsCount;
        }
    }
    public CellBuilder CreateCellBuilder()
    {
        int bitsCount = (LevelMask == 0 ? 0 : 16) + DataLength + PrefixLength;
        byte[] payload = new byte[BitsHelper.GetBytesCount(bitsCount)];

        return new(payload, bitsCount, new Cell[RefsCount]);
    }
}