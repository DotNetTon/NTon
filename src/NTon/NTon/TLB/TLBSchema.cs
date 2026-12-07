using System.Text.Json.Serialization;
using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// Represents a TL-B schema.
/// </summary>
/// <inheritdoc cref="ITLBSchema"/>
public abstract record TLBSchema : ITLBSchema
{
    /// <summary>
    /// A cell from which this TL-B schema was deserialized.
    /// </summary>
    [JsonIgnore]
    internal Cell? SourceCell { get; set; }

    /// <summary>
    /// Initializes a new instance of a TL-B schema with empty parameters.
    /// </summary>
    public TLBSchema() { }

    /// <summary>
    /// Clones a TL-B schema.
    /// This constructor don't set <see cref="SourceCell"/> field to prevent cloning wrong TL-B schema cell.
    /// </summary>
    protected TLBSchema(TLBSchema _) { }

#pragma warning disable IDE0060 // Remove unused parameter
    /// <summary>
    /// Initializes a new instance of a TL-B schema from data from a <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.Load" path="/exception"/>
    public TLBSchema(ref CellSlice slice) { }
#pragma warning restore IDE0060 // Remove unused parameter
    public virtual int GetPayloadSize() => -1;
    public abstract void Serialize(ref CellBuilder builder);
    public Cell ToCell(bool useSourceCell = true)
    {
        if (!useSourceCell)
            return Cell.FromSchema(this);

        Cell? sourceCell = SourceCell;

        if (sourceCell is not null)
            return sourceCell;

        sourceCell = Cell.FromSchema(this);
        SourceCell = sourceCell;

        return sourceCell;
    }
    public virtual Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public virtual bool Equals(TLBSchema? other) => other is not null;
    public override int GetHashCode() => 0;
}