using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB;

/// <summary>
/// Represents a TL-B reference that contains other <see cref="ITLBSchema"/> in a reference.
/// </summary>
/// <typeparam name="T">The type of reference.</typeparam>
[RefJsonConverter]
[TLBSchema("^Any")]
public readonly struct Ref<T> : IDeserializableTLBSchema<Ref<T>>
    where T : IDeserializableTLBSchema<T>
{
    /// <summary>
    /// The value of this schema.
    /// </summary>
    public T Value { get; }

    /// <summary>
    /// Initializes a new instance of the TL-B reference from an object.
    /// </summary>
    public Ref(T value) => Value = value;

    /// <summary>
    /// Initializes a new instance of the TL-B reference from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadRef{T}()" path="/exception"/>
    public Ref(ref CellSlice slice) => Value = slice.LoadRef<T>();
    public int GetPayloadSize() => 0;
    public void Serialize(ref CellBuilder builder) => builder.StoreRefSchema(Value);
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public static Ref<T> Deserialize(ref CellSlice slice) => new(ref slice);
    public static implicit operator Ref<T>(T value) => new(value);
    public static implicit operator T(Ref<T> @ref) => @ref.Value;
}