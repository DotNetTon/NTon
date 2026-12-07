using NTon.TLB;

namespace NTon.Base.TLB.OutActions;

[TLBSchema("libref_hash$0 lib_hash:bits256 = LibRef")]
public record LibraryHash : LibRef
{
    internal const bool OpCode = false;
    public Hash Value { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public LibraryHash() { }

    /// <inheritdoc/>
    internal LibraryHash(ref CellSlice slice) : base(ref slice) => Value = new(ref slice);
    public override int GetPayloadSize() => 257;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(OpCode);
        builder.StoreSchema(Value);
    }
}