using NTon.TLB.Cells;

namespace NTon.TLB;

public class CellBuilderException(string message, ref CellBuilder builder) : InvalidOperationException(message)
{
    public Cell Cell { get; } = new(
        builder.Payload.ToArray(),
        builder.Refs[..builder.RefIndex].ToArray(),
        builder.BitsUsed
    );
    public int BitsUsed { get; } = builder.BitsUsed;
    public int RefIndex { get; } = builder.RefIndex;
}