using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Json;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Base.TLB;

/// <summary>
/// Represents an undefined <see cref="ITLBSchema"/> type.
/// <para>This object can be converted from or to another defined <see cref="ITLBSchema"/> type.</para>
/// </summary>
[TLBSchema("_ (Message Any) = MessageAny")]
public sealed record Any : IDeserializableTLBSchema<Any>
{
    /// <summary>
    /// The value that represents an empty type (based on <see cref="Cell.Empty"/>).
    /// </summary>
    public static Any Empty { get; } = new();

    /// <summary>
    /// Returns the <see cref="OpCodeTLBSchema{TSelf}.OpCode"/> if exists.
    /// </summary>
    [JsonConverter(typeof(HexNumberJsonConverter<uint>))]
    [JsonPropertyName("opcode")]
    public uint? OpCode { get; }

    /// <summary>
    /// The cell that contains the data of this schema.
    /// </summary>
    [JsonPropertyName("cell")]
    public Cell SourceCell { get; } = Cell.Empty;

    /// <summary>
    /// Initializes a new <u>empty</u> instance of the <see cref="Any"/> class.
    /// </summary>
    public Any() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Any"/> class from another <see cref="ITLBSchema"/>.
    /// </summary>
    /// <param name="schema">The another <see cref="ITLBSchema"/>.</param>
    public Any(ITLBSchema schema) : this(schema.ToCell()) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Any"/> class from <see cref="Cell"/>.
    /// </summary>
    /// <param name="sourceCell">Custom payload presented as a <see cref="Cell"/>.</param>
    [JsonConstructor]
    public Any(Cell sourceCell) // Don't rename this parameter. It should be equal to the SourceCell property name
    {
        SourceCell = sourceCell;
        OpCode = DetectOpCode();
    }
    public int GetPayloadSize() => SourceCell.BitsCount;
    public void Serialize(ref CellBuilder builder)
    {
        if (!SourceCell.IsEmpty())
            builder.StoreSlice(SourceCell);
    }
    public Cell ToCell(bool useSourceCell = true) => SourceCell;
    public Hash GetHash(bool useSourceCell = true) => SourceCell.GetHash();

    /// <summary>
    /// Detects opcode.
    /// <para>If <see cref="SourceCell"/> is longer than 32 bits, reads them, converts them to <see cref="uint"/> and returns it;
    /// otherwise returns null.</para>
    /// </summary>
    /// <returns>The opcode read, or null if it could not be read.</returns>
    private uint? DetectOpCode()
    {
        if (SourceCell.BitsCount >= BitsHelper.BitsInInt)
            return BinaryPrimitives.ReadUInt32BigEndian(SourceCell.Payload.Span);

        return null;
    }

    /// <summary>
    /// Detects a type of TL-B schema by <see cref="OpCode"/> and to cast this <see cref="Any"/> schema to detected type.
    /// <para>
    /// It will be cast only for known types that implemented the <see cref="IOpCodeTLBSchema"/> interface.
    /// </para>
    /// </summary>
    /// <returns>The cast schema.</returns>
    /// <exception cref="InvalidOperationException"/>
    /// <exception cref="CellSliceException"/>
    public IOpCodeTLBSchema Cast()
    {
        return !OpCode.HasValue
            ? throw new InvalidOperationException("Can't find constructor. Unknow type.")
            : TLBSchemaMap.GetConstructor(OpCode.Value)(SourceCell);
    }

    /// <summary>
    /// Tries to detect a type of TL-B schema by <see cref="OpCode"/> and to cast this <see cref="Any"/> schema to detected type.
    /// <para>
    /// It will be cast only for known types that implemented the <see cref="IOpCodeTLBSchema"/> interface.
    /// </para>
    /// </summary>
    /// <param name="schema">The cast schema.</param>
    /// <returns>
    /// <see cref="bool">true</see> if this <see cref="Any"/> schema is cast to a known object;
    /// otherwise, <see cref="bool">false</see>.
    /// </returns>
    /// <exception cref="CellSliceException"/>
    public bool TryCast([NotNullWhen(true)] out IOpCodeTLBSchema? schema)
    {
        if (
            OpCode.HasValue &&
            TLBSchemaMap.OpCodeMap.TryGetValue(OpCode.Value, out TLBSchemaConstructor? constructor)
        )
        {
            schema = constructor(SourceCell);

            return true;
        }

        schema = null;

        return false;
    }

    /// <summary>
    /// Tries to cast this <see cref="Any"/> schema to detected type.
    /// <para>
    /// It will be cast only for known types that implemented the <see cref="IOpCodeTLBSchema"/> interface.
    /// </para>
    /// </summary>
    /// <param name="schema">The cast schema.</param>
    /// <typeparam name="T">The type to convert to.</typeparam>
    /// <returns>
    /// <see cref="bool">true</see> if this <see cref="Any"/> schema's <see cref="OpCode"/>
    /// equals to castable object's opcode and is cast to a known object; otherwise, <see cref="bool">false</see>.
    /// </returns>
    /// <exception cref="CellSliceException"/>
    public bool TryCastTo<T>([NotNullWhen(true)] out T? schema)
        where T : IOpCodeTLBSchema, IDeserializableTLBSchema<T>
    {
        if (OpCode.HasValue && OpCode == T.OpCode)
        {
            schema = SourceCell.Load<T>();

            return true;
        }

        schema = default;

        return false;
    }

    /// <summary>
    /// Casts this <see cref="Any"/> schema to specified <see cref="IDeserializableTLBSchema{T}">deserializable TL-B schema</see>.
    /// </summary>
    /// <typeparam name="T">The type to convert to.</typeparam>
    /// <returns>The cast schema.</returns>
    /// <exception cref="CellSliceException"/>
    public T CastTo<T>()
        where T : IDeserializableTLBSchema<T>
        => SourceCell.Load<T>();
    public override int GetHashCode() => SourceCell.GetHashCode();
    public bool Equals(Any? other) => other != null && SourceCell.Equals(other.SourceCell);
    public override string ToString() => SourceCell.Dump();
    public static Any Deserialize(ref CellSlice slice) => new(slice.LoadAsCell());
    public static Any Deserialize(Cell cell) => new(cell);
}