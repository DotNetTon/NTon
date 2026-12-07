using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB;

/// <summary>
/// The Unary functional type is commonly used for dynamic sizing in structures.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/tl-b-types#unary"/>
[TLBSchema("unary_zero$0 = Unary ~0")]
[TLBSchema("unary_succ$1 {n:#} x:(Unary ~n) = Unary ~(n + 1)")]
public readonly ref struct Unary
{
    /// <summary>
    /// The number of non-zero bits in a row.
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Unary"/> class with a specified number of non-zero bits.
    /// </summary>
    /// <param name="count">The number of non-zero bits in a row.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public Unary(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        Count = count;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Unary"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadBit" path="/exception"/>
    public Unary(ref CellSlice slice)
    {
        while (slice.LoadBit())
            Count++;
    }
    public int GetPayloadSize() => Count + 1;
    public void Serialize(ref CellBuilder builder)
    {
        switch (Count)
        {
            case 1:
                builder.StoreBit(true);
                break;
            case > 1:
                builder.StoreBits(true, Count);
                break;
        }

        builder.StoreBit(false);
    }
    public Cell ToCell(bool useSourceCell = true)
    {
        CellBuilder builder = Cell.BeginCell();
        Serialize(ref builder);

        return builder.EndCell();
    }
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
}