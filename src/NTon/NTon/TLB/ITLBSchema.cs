using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// Exposes a TL-B schema.
/// </summary>
/// <remarks>
/// This schema can be (de)serialized from a <see cref="Cell"/>.
/// </remarks>
/// <seealso href="https://docs.ton.org/develop/data-formats/tl-b-language"/>
public interface ITLBSchema
{
    /// <summary>
    /// The metadata of this TL-B schema.
    /// </summary>
    static virtual TLBSchemaAttribute MetaData => throw new NotSupportedException(
        $"Interface of the TL-B schema can't have attribute '{nameof(TLBSchemaAttribute)}'."
    );

    /// <summary>
    /// Computes the number of bits needed to store this TL-B schema.
    /// </summary>
    /// <returns>The number of bits.</returns>
    int GetPayloadSize();

    /// <summary>
    /// Serializes this TL-B schema to a specified <see cref="CellBuilder"/>.
    /// </summary>
    /// <param name="builder">The cell builder.</param>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellBuilderException"/>
    void Serialize(ref CellBuilder builder);

    /// <summary>
    /// Serializes this TL-B schema to a <see cref="Cell"/>.
    /// </summary>
    /// <param name="useSourceCell">
    /// If <see cref="bool">true</see>, it will return the cell from which this schema was deserialized;
    /// otherwise, the data will be re-serialized.
    /// </param>
    /// <returns>The cell that contains serialized data of this schema.</returns>
    /// <inheritdoc cref="Serialize(ref CellBuilder)" path="/exception"/>
    Cell ToCell(bool useSourceCell = true);

    /// <summary>
    /// Returns a hash of this TL-B schema.
    /// </summary>
    /// <remarks>The hash will be calculated from the cell into which this schema will be serialized.</remarks>
    /// <param name="useSourceCell">
    /// If <see cref="bool">true</see>, the hash will be from the cell from which this schema was deserialized;
    /// otherwise, the cell will be re-serialized.
    /// </param>
    /// <returns>The hash of this schema.</returns>
    /// <inheritdoc cref="ToCell" path="/exception"/>
    Hash GetHash(bool useSourceCell = true);
}