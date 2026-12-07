namespace NTon.TLB.Cells.Bag;

internal readonly ref struct FlattenIndex(Cell[] rootCells)
{
    public List<Cell> SortedCells { get; } = new(Cell.PayloadSizeNeeded);
    private readonly HashSet<Cell> _uniqueIndex = new(Cell.PayloadSizeNeeded);
    public void Sort()
    {
        for (int i = 0, count = rootCells.Length; i < count; i++)
        {
            ref Cell cell = ref rootCells[i];

            StoreCell(ref cell);
            RecursiveStoreCell(cell);
        }

        bool verifyOrder = true;

        while (verifyOrder)
        {
            verifyOrder = false;

            for (int i = 0, count = SortedCells.Count; i < count; i++)
            {
                Cell cell = SortedCells[i];
                ReadOnlySpan<Cell> cellRefs = cell.Refs.Span;
                int cellIndex = cell.Index;

                for (int q = 0, refsCount = cellRefs.Length; q < refsCount; q++)
                {
                    int refCellIndex = cellRefs[q].Index;

                    if (refCellIndex >= cellIndex)
                        continue;

                    FlipCells(refCellIndex, cellIndex);
                    verifyOrder = true;
                }
            }
        }
    }
    private void StoreCell(ref Cell cell)
    {
        // If the new cell is already in the index, use the existing cell.
        if (_uniqueIndex.TryGetValue(cell, out Cell? existsCell))
        {
            // Do not replace the new cell with the existing one if their references match.
            if (!ReferenceEquals(existsCell, cell))
                cell = existsCell;
        }
        else if (_uniqueIndex.Add(cell))
        {
            cell.Index = SortedCells.Count;
            SortedCells.Add(cell);
        }
        else
        {
            throw new InvalidOperationException("The cell does not exist in the index and cannot be added.");
        }
    }
    private void RecursiveStoreCell(Cell cell)
    {
        Span<Cell> cellRefs = cell.Refs.GetSpan();
        int refsCount = cell.Refs.Count;

        for (int i = 0; i < refsCount; i++)
            StoreCell(ref cellRefs[i]);

        for (int i = 0; i < refsCount; i++)
            RecursiveStoreCell(cellRefs[i]);
    }
    private void FlipCells(int index1, int index2)
    {
        Cell cell1 = SortedCells[index1];
        Cell cell2 = SortedCells[index2];

        cell1.Index = index2;
        cell2.Index = index1;

        SortedCells[index1] = cell2;
        SortedCells[index2] = cell1;
    }
}