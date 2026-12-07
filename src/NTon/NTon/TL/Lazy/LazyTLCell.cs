using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;

namespace NTon.TL.Lazy;

public class LazyTLCell : LazyTLData<Cell>
{
    private BoC? _boc;

    /// <inheritdoc/>
    public LazyTLCell(ref TLReader reader) : base(ref reader) { }

    /// <inheritdoc/>
    public LazyTLCell(Cell value) : base(value)
    {
        _boc = value.ToBoC(new BoCParams { WithCrc = true });
        DataSize = _boc.GetPayloadSize();
    }
    protected override Cell DeserializeValue(ReadOnlySpan<byte> bytes)
    {
        _boc = new(bytes);

        return _boc.RootCells[0];
    }
    protected override void SerializeValue(ref TLWriter writer)
    {
        writer.Position = _boc!.ToBytes(writer.Data);
    }
}