using NTon.TLB.Cells;

namespace NTon.TLB;

public class CellSliceException(string message, ref CellSlice slice) : InvalidOperationException(message)
{
    public Cell Cell { get; } = new(slice.Payload.ToArray(), slice.Refs.ToArray(), slice.BitsLength);
    public int BitsUsed { get; } = slice.BitsUsed;
    public int RefIndex { get; } = slice.RefIndex;
}