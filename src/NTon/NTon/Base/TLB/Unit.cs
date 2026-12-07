using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB;

/// <summary>
/// Represents a TL-B unit that stored nothing.
/// </summary>
[TLBSchema("unit$_ = Unit")]
[TLBSchema("true$_ = True")]
public readonly struct Unit : IDeserializableTLBSchema<Unit>
{
    /// <summary>
    /// The instance of the TL-B unit.
    /// </summary>
    public static Unit Instance { get; } = new();

    /// <summary>
    /// Initializes a new instance of the TL-B unit.
    /// </summary>
    public Unit() { }
    public int GetPayloadSize() => 0;
    public void Serialize(ref CellBuilder builder) { }
    public Cell ToCell(bool useSourceCell = true) => Cell.Empty;
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public static Unit Deserialize(ref CellSlice slice) => new();
}