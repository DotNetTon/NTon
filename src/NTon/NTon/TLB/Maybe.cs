using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// The Maybe type (nullable object) is used in conjunction with optional values.
/// In these instances, if the first bit is 0, the value itself is not serialized (and is actually skipped),
/// while if the value is 1, it is serialized.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/tl-b-types#maybe"/>
[TLBSchema("nothing$0 {X:Type} = Maybe X")]
[TLBSchema("just$1 {X:Type} value:X = Maybe X")]
public static class Maybe
{
    /// <param name="slice">The cell slice.</param>
    extension(ref CellSlice slice)
    {
        /// <summary>
        /// Deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from this slice as a nullable object.
        /// </summary>
        /// <inheritdoc cref="CellSlice.Load{T}()"/>
        public T? LoadMaybe<T>()
            where T : IDeserializableTLBSchema<T>
            => slice.LoadBit() ? slice.Load<T>() : default;

        /// <summary>
        /// Deserializes the specified object (schema or value) from this slice as a nullable object.
        /// </summary>
        /// <param name="deserializer">The object deserializer.</param>
        /// <returns>The deserialized object.</returns>
        /// <inheritdoc cref="CellSlice.Load{T}()"/>
        public T? LoadMaybe<T>(TLBDeserializer<T> deserializer)
            where T : IDeserializableTLBSchema<T>
            => slice.LoadBit() ? deserializer(ref slice) : default;

        /// <summary>
        /// Deserializes the specified object (schema or value) from this slice as a nullable object.
        /// </summary>
        /// <param name="deserializer">The object deserializer.</param>
        /// <returns>The deserialized object.</returns>
        /// <inheritdoc cref="CellSlice.Load{T}()"/>
        public T? LoadMaybeValue<T>(TLBDeserializer<T> deserializer)
            where T : struct
            => slice.LoadBit() ? deserializer(ref slice) : null;

        /// <summary>
        /// Loads a reference as a Maybe object.
        /// </summary>
        /// <inheritdoc cref="CellSlice.LoadRef()"/>
        public Cell? LoadMaybeRef()
            => slice.LoadBit() ? slice.LoadRef() : null;

        /// <summary>
        /// Loads a reference and deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from the loaded cell as a nullable object.
        /// <para>If a schema derived from type <see cref="TLBSchema"/>, the source cell will be settled to a deserialized instance.</para>
        /// </summary>
        /// <inheritdoc cref="CellSlice.LoadRef{T}()"/>
        public T? LoadMaybeRef<T>()
            where T : IDeserializableTLBSchema<T>
            => slice.LoadBit() ? slice.LoadRef<T>() : default;
    }

    /// <param name="builder">The cell builder.</param>
    extension(ref CellBuilder builder)
    {
        /// <summary>
        /// Serializes the specified <see cref="ITLBSchema">TL-B schema</see> as a nullable object and
        /// stores payload and references to this <see cref="CellBuilder"/>.
        /// </summary>
        /// <param name="schema">The <see cref="ITLBSchema">TL-B schema</see>.</param>
        /// <inheritdoc cref="CellBuilder.StoreSchema(ITLBSchema)"/>
        public void StoreMaybe(ITLBSchema? schema)
        {
            if (schema is not null)
            {
                builder.StoreBit(true);
                builder.StoreSchema(schema);
            }
            else
            {
                builder.StoreBit(false);
            }
        }

        /// <summary>
        /// Serializes the specified schema as a nullable object and
        /// stores payload and references to this <see cref="CellBuilder"/>.
        /// </summary>
        /// <typeparam name="T">The type to serialize.</typeparam>
        /// <param name="value">The schema to serialize.</param>
        /// <param name="serializer">The schema serializer.</param>
        /// <inheritdoc cref="CellBuilder.StoreSchema(ITLBSchema)"/>
        public void StoreMaybe<T>(T? value, TLBSerializer<T> serializer)
            where T : ITLBSchema
        {
            if (value is not null)
            {
                builder.StoreBit(true);
                serializer(ref builder, value);
            }
            else
            {
                builder.StoreBit(false);
            }
        }

        /// <summary>
        /// Serializes the specified value as a nullable object and
        /// stores payload and references to this <see cref="CellBuilder"/>.
        /// </summary>
        /// <typeparam name="T">The type to serialize.</typeparam>
        /// <param name="value">The value to serialize.</param>
        /// <param name="serializer">The value serializer.</param>
        /// <inheritdoc cref="CellBuilder.StoreSchema(ITLBSchema)"/>
        public void StoreMaybeValue<T>(T? value, TLBSerializer<T> serializer)
            where T : struct
        {
            if (value is not null)
            {
                builder.StoreBit(true);
                serializer(ref builder, value.Value);
            }
            else
            {
                builder.StoreBit(false);
            }
        }

        /// <summary>
        /// Stores a reference as a nullable object.
        /// </summary>
        /// <param name="cell">The reference.</param>
        /// <inheritdoc cref="CellBuilder.StoreRef(Cell)"/>
        public void StoreMaybeRef(Cell? cell)
        {
            if (cell is not null)
            {
                builder.StoreBit(true);
                builder.StoreRef(cell);
            }
            else
            {
                builder.StoreBit(false);
            }
        }

        /// <summary>
        /// Serializes the specified <see cref="ITLBSchema">TL-B schema</see> as a nullable object and
        /// stores payload and references to a new reference in this <see cref="CellBuilder"/>.
        /// </summary>
        /// <param name="schema">The <see cref="ITLBSchema">TL-B schema</see></param>
        /// <inheritdoc cref="CellBuilder.StoreRefSchema(ITLBSchema)"/>
        public void StoreMaybeRef(ITLBSchema? schema)
        {
            if (schema is not null)
            {
                builder.StoreBit(true);
                builder.StoreRefSchema(schema);
            }
            else
            {
                builder.StoreBit(false);
            }
        }
    }
}