using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// The Either type is used when one of two resulting types are possible.
/// In this case, the type choice depends on the prefix bit shown.
/// If the prefix bit is 0, the left type is serialized, while if the 1 prefix bit is used, the right one is serialized. 
/// <para>It is used, for example, when serializing messages, when the body is either part of the main cell or linked to another cell.</para>
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/tl-b-types#either"/>
[TLBSchema("left$0 {X:Type} {Y:Type} value:X = Either X Y")]
[TLBSchema("right$1 {X:Type} {Y:Type} value:Y = Either X Y")]
[TLBSchema("_ init:(Maybe (Either StateInit ^StateInit)) = EitherStateInit")]
public static class Either
{
    /// <param name="slice">The cell slice.</param>
    extension(ref CellSlice slice)
    {
        /// <summary>
        /// Loads a reference as an Either object.
        /// <para>(Either Cell ^Cell)</para>
        /// </summary>
        /// <param name="inRef">The flag indicates that the object was stored in a reference.</param>
        /// <inheritdoc cref="CellSlice.LoadRef()"/>
        public Cell LoadEitherRef(out bool inRef)
        {
            inRef = slice.LoadBit();

            if (!inRef)
            {
                if (slice.BitsAvailable > 0 || slice.RefsAvailable > 0)
                    return slice.LoadAsCell();

                return Cell.Empty;
            }

            return slice.LoadRef();
        }

        /// <summary>
        /// Deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> as an Either object.
        /// <para>If a schema derived from type <see cref="TLBSchema"/>, the source cell will be settled to a deserialized instance.</para>
        /// <para>(Either T ^T)</para>
        /// </summary>
        /// <param name="inRef">The flag indicates that the object was stored in a reference.</param>
        /// <inheritdoc cref="CellSlice.LoadRef{T}()"/>
        public T LoadEitherRef<T>(out bool inRef)
            where T : IDeserializableTLBSchema<T>
        {
            inRef = slice.LoadBit();

            return !inRef ? slice.Load<T>() : slice.LoadRef<T>();
        }
    }

    /// <param name="builder">The cell builder.</param>
    extension(ref CellBuilder builder)
    {
        /// <summary>
        /// Stores a reference as an Either object.
        /// <para>
        /// The references will be placed in the current cell if the number of bits and
        /// free references is enough to store it; otherwise in the reference.
        /// </para>
        /// <para>(Either Cell ^Cell)</para>
        /// </summary>
        /// <param name="cell">The reference.</param>
        /// <inheritdoc cref="CellBuilder.StoreRef(Cell)"/>
        public void StoreEitherRef(Cell cell)
        {
            if (cell.BitsCount > 0 || cell.Refs.Count > 0)
            {
                if (builder.AreBitsAvailable(cell.BitsCount + 1) && builder.AreRefsAvailable(cell.Refs.Count))
                {
                    builder.StoreBit(false);
                    builder.StoreSlice(cell);
                }
                else
                {
                    builder.StoreBit(true);
                    builder.StoreRef(cell);
                }
            }
            else
            {
                builder.StoreBit(false);
            }
        }

        /// <summary>
        /// Serializes the specified <see cref="ITLBSchema">TL-B schema</see> as an Either object and stores.
        /// <para>
        /// The schema will be placed in the current cell if the number of bits and
        /// free references is enough to store it; otherwise in the reference.
        /// </para>
        /// <para>(Either T ^T)</para>
        /// </summary>
        /// <param name="schema">The <see cref="ITLBSchema">TL-B schema</see>.</param>
        /// <inheritdoc cref="CellBuilder.StoreRefSchema(ITLBSchema)"/>
        public void StoreEitherRefSchema(ITLBSchema schema) => builder.StoreEitherRef(schema.ToCell());
    }
}