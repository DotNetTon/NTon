using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// Represents a deserializer of a <see cref="IOpCodeTLBSchema">TL-B schema with an opcode</see>
/// that will be initialized from data read from a <see cref="Cell"/>.
/// </summary>
/// <param name="cell">The cell.</param>
/// <returns>The deserialized object.</returns>
/// <inheritdoc cref="IDeserializableTLBSchema{TSelf}.Deserialize(Cell, CellSliceContext?)" path="/exception"/>
public delegate IOpCodeTLBSchema TLBSchemaConstructor(Cell cell);

/// <summary>
/// Represents a deserializer of a non-TL-B schema (e.g. <see cref="int"/>)
/// that will be initialized from data read from a <see cref="CellSlice"/>.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="slice">The cell slice.</param>
/// <returns>The deserialized object.</returns>
public delegate T TLBDeserializer<out T>(ref CellSlice slice);

/// <summary>
/// Represents a serializer of a non-TL-B schema (e.g. <see cref="int"/>)
/// that will be initialized to store data into a <see cref="CellBuilder"/>.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="builder">The cell builder.</param>
/// <param name="builder">The value to serialize.</param>
public delegate void TLBSerializer<in T>(ref CellBuilder builder, T value);