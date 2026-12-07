using NTon.Base.TLB.Shard;
using NTon.Utils;

namespace NTon.TLB.Cells.Bag;

public static class CompressedBoC
{
    private const int MaxNodesCount = 1048576; // 1 << 20
    private const int KmuCellOrderInRoot = 2;
    public static Cell[] Decompress(ArraySegment<byte> data, Cell? state = null)
    {
        CompressedBoCReader reader = new(data);

        // Read root count
        int rootCount = reader.ReadInt32();

        // We assume that each root should take at least 1 byte in the decompressed payload.
        if (rootCount <= 0 || rootCount > BoC.DefaultMaxRoots || rootCount > data.Count)
            throw new BoCException("Invalid root count", ref reader);

        Span<int> rootIndexes = rootCount <= 1024
            ? stackalloc int[rootCount]
            : new int[rootCount];

        for (int i = 0; i < rootCount; i++)
            rootIndexes[i] = reader.ReadInt32();

        int nodeCount = reader.ReadInt32();

        // We assume that each cell should take at least 1 byte, even effectively serialized
        // Otherwise it means that provided node_count is incorrect
        if (nodeCount <= 0 || nodeCount > MaxNodesCount || nodeCount > data.Count)
            throw new BoCException("Invalid node count", ref reader);

        // Validate root indexes
        for (int i = 0; i < rootCount; i++)
        {
            if (rootIndexes[i] >= nodeCount)
                throw new BoCException("Invalid root index", ref reader);
        }

        Span<CompressedBoCCell> cells = nodeCount <= 1024
            ? stackalloc CompressedBoCCell[nodeCount]
            : new CompressedBoCCell[nodeCount];

        for (int i = 0; i < nodeCount; i++)
            cells[i] = new(i, ref reader);

        int[,] bocGraph = new int[nodeCount, 4];

        for (int i = 0; i < nodeCount; i++)
        {
            CompressedBoCCell cell = cells[i];

            for (int q = 0, refsCount = cell.RefsCount; q < refsCount; q++)
            {
                if (reader.ReadBit())
                    bocGraph[i, q] = i + 1;
            }
        }

        //CellBuilder[] builders = new CellBuilder[nodeCount];
        Span<byte> dataBuffer = stackalloc byte[128];

        for (int i = 0; i < nodeCount; i++)
        {
            CompressedBoCCell cell = cells[i];

            if (cell.IsDepthBalance)
                continue;

            int length = cell.PrefixLength;
            CellBuilder builder = /*builders[i] =*/ cell.CreateCellBuilder();

            if (cell.LevelMask > 0)
                builder.StoreInt16((short)((1 << 8) + cell.LevelMask));

            if (length > 0)
            {
                reader.LoadBitsAsBytesTo(dataBuffer, length);
                builder.StoreBytes(dataBuffer, length);
            }
        }

        for (int i = 0; i < nodeCount; i++)
        {
            CompressedBoCCell cell = cells[i];
            int refsCount = cell.RefsCount;

            if (nodeCount <= i + 3)
            {
                for (int q = 0; q < refsCount; q++)
                {
                    if (bocGraph[i, q] == 0)
                        bocGraph[i, q] = i + 2;
                }

                continue;
            }

            for (int q = 0; q < refsCount; q++)
            {
                if (bocGraph[i, q] == 0)
                {
                    int prefSize = reader.BitsUsed;
                    int remainingNodes = nodeCount - i - 3;  // Always > 0 because of above node count check
                    int requiredBits = 32 - int.LeadingZeroCount(remainingNodes);

                    if (requiredBits < 8 - (prefSize + 1) % 8 + 1)
                    {
                        bocGraph[i, q] = (int)reader.ReadUInt32(requiredBits) + i + 2;
                    }
                    else
                    {
                        if (reader.ReadBit())
                        {
                            prefSize = reader.BitsUsed;
                            int availableBits = BitsHelper.BitsInByte - prefSize % BitsHelper.BitsInByte;
                            bocGraph[i, q] = (int)reader.ReadUInt32(availableBits) + i + 2;
                        }
                        else
                        {
                            bocGraph[i, q] = (int)reader.ReadUInt32(requiredBits) + i + 2;
                        }
                    }
                }
            }
        }

        // Check if all graph connections are valid
        for (int i = 0; i < nodeCount; i++)
        {
            for (int q = 0, refsCount = cells[i].RefsCount; q < refsCount; q++)
            {
                int childNode = bocGraph[i, q];

                if (childNode >= nodeCount)
                    throw new BoCException("Invalid graph connection", ref reader);

                if (childNode <= i)
                    throw new BoCException("Circular reference in graph", ref reader);
            }
        }

        // Align to byte boundary
        if (reader.BitsAreShifted && reader.ReadInt32(reader.BitNumber) != 0)
            throw new BoCException("Non-zero padding bits", ref reader);

        for (int i = 0; i < nodeCount; i++)
        {
            CompressedBoCCell cell = cells[i];

            if (cell.IsDepthBalance)
                continue;

            int paddingBits = 0;

            if (cell is { LevelMask: 0, IsDataSmall: false })
            {
                do
                    paddingBits++;
                while (!reader.ReadBit());
            }

            if (cell.DataLength < paddingBits)
                throw new BoCException("Invalid cell data length", ref reader);

            int remainingDataBits = cell.DataLength - paddingBits;

            if (remainingDataBits > 0)
            {
                reader.LoadBitsAsBytesTo(dataBuffer, remainingDataBits);
                //builders[i].StoreBytes(dataBuffer, remainingDataBits);
            }
        }

        int unusedBits = reader.BitsAvailable;

        if (unusedBits > 0)
        {
            if (unusedBits >= BitsHelper.BitsInByte)
                throw new BoCException("Trailing unused data", ref reader);

            if (reader.ReadInt32(unusedBits) != 0)
                throw new BoCException("Trailing unused data", ref reader);
        }

        Span<short> nodeDepth = nodeCount <= 1024 ? stackalloc short[nodeCount] : new short[nodeCount];

        for (int i = nodeCount - 1; i >= 0; i--)
        {
            int refsCount = cells[i].RefsCount;

            if (refsCount > 0)
            {
                short maxChildDepth = 0;

                for (int q = 0; q < refsCount; q++)
                    maxChildDepth = short.Max(maxChildDepth, nodeDepth[bocGraph[i, q]]);

                if (maxChildDepth > Cell.MaxDepth)
                    throw new BoCException("Cell depth too large", ref reader);

                nodeDepth[i] = ++maxChildDepth;
            }
        }

        Cell[] nodes = new Cell[nodeCount];
        Cell[] rootNodes = new Cell[rootCount];

        void FinalizeNodeFromBuilder(CompressedBoCCell cell, CellBuilder builder)
        {
            bool isSpecial = cell.IsSpecial;
            CellType cellType = CellType.Ordinary;
            int levelMask = 0;

            for (int j = 0, refsCount = cell.RefsCount; j < refsCount; j++)
            {
                Cell cellRef = nodes[bocGraph[cell.Index, j]];
                builder.StoreRef(cellRef);

                if (!isSpecial)
                    levelMask |= cellRef.LevelMask.Mask;
            }

            if (isSpecial)
            {
                if (builder.BitsUsed < 8)
                    throw new Exception("Invalid special cell data length.");

                cellType = (CellType)builder.Payload[0];
                levelMask = cell.LevelMask;
            }

            nodes[cell.Index] = builder.EndCell(cellType, levelMask);
        }

        void FinalizeNode(CompressedBoCCell cell)
        {
            if (cell.IsDepthBalance)
                throw new Exception("Depth-balance node must be reconstructed under MerkleUpdate");

            //FinalizeNodeFromBuilder(cell, builders[cell.Index]);
            FinalizeNodeFromBuilder(cell, Cell.BeginCell());
        }

        bool IsMerkleUpdateNode(CompressedBoCCell cell)
        {
            if (!cell.IsSpecial)
                return false;

            if (cell.LevelMask != 0)
                return false;

            //if (prefix[index] + suffix[index] < BitsHelper.BitsInByte)
            //    return false;

            byte firstByte = 0;

            for (int i = 0; i < BitsHelper.BitsInByte; i++)
            {
                //bool bit = i < prefix[index] ? prefix.bits()[i] : suffix.bits()[i - prefix[index]];
                //firstByte = static_cast<td::uint8>((firstByte << 1) | static_cast<td::uint8>(bit));
            }

            return true;
        }

        UInt128? ExtractBalanceFromDepthBalanceInfo(Cell cell)
        {
            if (cell is { IsExotic: false, BitsCount: >= 2 })
            {
                CellSlice slice = cell.BeginParse();

                if (slice.LoadUInt8(2) == 0)
                {
                    try
                    {
                        DepthBalanceInfo balanceInfo = new(ref slice);

                        if (balanceInfo.SplitDepth != 0 || balanceInfo.Balance.Other.Count != 0)
                            return null;

                        return balanceInfo.Balance.Grams.Value;
                    }
                    catch { }
                }
            }

            return null;
        }

        UInt128? ProcessShardAccountsVertex(Cell left, Cell right)
        {
            UInt128? balanceLeft = ExtractBalanceFromDepthBalanceInfo(left);
            UInt128? balanceRight = ExtractBalanceFromDepthBalanceInfo(right);

            if (balanceLeft is not null && balanceRight is not null)
                return balanceRight.Value - balanceLeft.Value;

            return null;
        }

        void BuildRightUnderMu(Span<CompressedBoCCell> cells, int leftIndex, int rightIndex, ref UInt128? sumDiffOut)
        {
            if (leftIndex != -1 && nodes[leftIndex] is null)
                throw new Exception("Missing reconstructed left node under MerkleUpdate");

            if (nodes[rightIndex] is not null)
            {
                if (leftIndex != -1 && sumDiffOut is not null)
                {
                    UInt128? vertexDiff = ProcessShardAccountsVertex(nodes[leftIndex], nodes[rightIndex]);

                    if (vertexDiff is not null)
                        sumDiffOut += vertexDiff.Value;
                }

                return;
            }

            CompressedBoCCell rightCell = cells[rightIndex];
            UInt128? curRightLeftDiff = null;
            UInt128? sumChildDiff = UInt128.Zero;

            for (int j = 0, refsCount = rightCell.RefsCount; j < refsCount; j++)
            {
                int rightChild = bocGraph[rightIndex, j];
                int leftChild = (leftIndex != -1 && j < cells[leftIndex].RefsCount) ? bocGraph[leftIndex, j] : -1;

                BuildRightUnderMu(cells, leftChild, rightChild, ref sumChildDiff);
            }

            if (rightCell.IsDepthBalance)
            {
                if (leftIndex == -1)
                    throw new Exception("Depth-balance left vertex has no grams");

                UInt128? balanceLeft = ExtractBalanceFromDepthBalanceInfo(nodes[leftIndex]);

                if (balanceLeft is null)
                    throw new Exception("Depth-balance left vertex has no grams.");

                CellBuilder builder = Cell.BeginCell();
                builder.StoreBits(false, 2);
                builder.StoreSchema(new DepthBalanceInfo
                {
                    SplitDepth = 0,
                    Balance = new()
                    {
                        Grams = balanceLeft.Value + sumChildDiff!.Value
                    }
                });

                FinalizeNodeFromBuilder(cells[rightIndex], builder);

                curRightLeftDiff = sumChildDiff;
            }
            else
            {
                FinalizeNode(rightCell);
            }

            if (curRightLeftDiff is null && leftIndex != -1)
                curRightLeftDiff = ProcessShardAccountsVertex(nodes[leftIndex], nodes[rightIndex]);

            if (curRightLeftDiff is not null)
                sumDiffOut += curRightLeftDiff.Value;
        }

        void BuildNode(Span<CompressedBoCCell> cells, int index, int mainMuCellIndex)
        {
            if (nodes[index] is not null)
                return;

            CompressedBoCCell cell = cells[index];
            int refsCount = cell.RefsCount;

            if (index == mainMuCellIndex && IsMerkleUpdateNode(cell))
            {
                if (refsCount != 2)
                    throw new Exception("MerkleUpdate node expected to have 2 references");

                int leftIndex = bocGraph[index, 0];
                int rightIndex = bocGraph[index, 1];

                if (state is not null)
                    throw new NotImplementedException("build_left_under_mu");
                else
                    BuildNode(cells, leftIndex, -1);

                UInt128? _ = null;
                BuildRightUnderMu(cells, leftIndex, rightIndex, ref _);
            }
            else
            {
                for (int j = 0; j < refsCount; j++)
                    BuildNode(cells, bocGraph[index, j], mainMuCellIndex);
            }

            FinalizeNode(cell);
        }

        for (int i = 0; i < rootCount; i++)
        {
            int rootIndex = rootIndexes[i];
            int mainMuCellIdx = -1;

            if (cells[rootIndex].RefsCount > KmuCellOrderInRoot)
                mainMuCellIdx = bocGraph[rootIndex, KmuCellOrderInRoot];

            BuildNode(cells, rootIndex, mainMuCellIdx);
        }

        for (int i = 0; i < rootCount; i++)
            rootNodes[i] = nodes[rootIndexes[i]];

        return rootNodes;
    }
}