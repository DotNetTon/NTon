using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// Exposes a deserializable <see cref="ITLBSchema"/>.
/// </summary>
/// <typeparam name="TSelf">The type that implements this interface.</typeparam>
public interface IDeserializableTLBSchema<out TSelf> : ITLBSchema
    where TSelf : IDeserializableTLBSchema<TSelf>
{
    /// <summary>
    /// Deserializes a new instance of this object from a <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <returns>The deserialized object.</returns>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    static abstract TSelf Deserialize(ref CellSlice slice);

    /// <summary>
    /// Deserializes a new instance of this object from a <see cref="Cell"/>.
    /// </summary>
    /// <param name="cell">The cell</param>
    /// <param name="context">The deserializing TLB schema context.</param>
    /// <inheritdoc cref="Deserialize(ref CellSlice)"/>
    static virtual TSelf Deserialize(Cell cell, CellSliceContext? context = null)
    {
        // TODO: After adding the pruned schema, need to change the condition in the BlockchainConfig.Read method
        if (cell.Type == CellType.Pruned)
            return default!;

        CellSlice slice = cell.BeginParse(context);
        TSelf instance = TSelf.Deserialize(ref slice);
        slice.EndParse();

        // TODO: set source cell in another place
        if (instance is TLBSchema cellSchema)
            cellSchema.SourceCell = cell;

        return instance;
    }

    /// <summary>
    /// Fallback method to create delegate in <see cref="TLBSchemaMap"/>.
    /// Delegate on method <see cref="Deserialize(Cell, CellSliceContext?)"/> throws <see cref="EntryPointNotFoundException"/>.
    /// </summary>
    /// <inheritdoc cref="Deserialize(Cell, CellSliceContext?)"/>
    internal static TSelf DeserializeDelegate(Cell cell) => TSelf.Deserialize(cell);
}