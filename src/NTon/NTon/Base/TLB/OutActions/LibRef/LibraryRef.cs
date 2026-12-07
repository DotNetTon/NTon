using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.OutActions;

[TLBSchema("libref_ref$1 library:^Cell = LibRef")]
public record LibraryRef : LibRef
{
    internal const bool OpCode = true;
    public Cell Value { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public LibraryRef() { }

    /// <inheritdoc/>
    internal LibraryRef(ref CellSlice slice) : base(ref slice) => Value = slice.LoadRef();
    public override int GetPayloadSize() => 1;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(OpCode);
        builder.StoreRef(Value);
    }
}