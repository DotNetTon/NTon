using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB;

/// <summary>
/// The extensions for the <see cref="Any"/> class.
/// </summary>
public static class AnySchemaExtensions
{
    /// <param name="source">The castable schema.</param>
    extension(ITLBSchema source)
    {
        /// <inheritdoc cref="Any.Cast()"/>
        /// <remarks>If castable schema is of type <see cref="Any"/>, an exception will be thrown.</remarks>
        /// <exception cref="InvalidCastException"/>
        public IOpCodeTLBSchema Cast() => AssertAny(source).Cast();

        /// <inheritdoc cref="Any.TryCast(out IOpCodeTLBSchema)"/>
        /// <remarks>If castable schema is of type <see cref="Any"/>, an exception will be thrown.</remarks>
        /// <exception cref="InvalidCastException"/>
        public bool TryCast([NotNullWhen(true)] out IOpCodeTLBSchema? schema)
            => AssertAny(source).TryCast(out schema);

        /// <inheritdoc cref="Any.TryCastTo{T}(out T)"/>
        /// <remarks>If castable schema is of type <see cref="Any"/>, an exception will be thrown.</remarks>
        /// <exception cref="InvalidCastException"/>
        public bool TryCastTo<T>([NotNullWhen(true)] out T? schema)
            where T : IOpCodeTLBSchema, IDeserializableTLBSchema<T>
            => AssertAny(source).TryCastTo(out schema);

        /// <inheritdoc cref="Any.CastTo()"/>
        /// <remarks>If castable schema is of type <see cref="Any"/>, an exception will be thrown.</remarks>
        /// <exception cref="InvalidCastException"/>
        public T CastTo<T>()
            where T : IDeserializableTLBSchema<T>
            => AssertAny(source).CastTo<T>();
    }

    /// <summary>
    /// Verifies that the <paramref name="source"/> schema is of type <see cref="Any"/>.
    /// <para>If it is not of type <see cref="Any"/>, an exception will be thrown.</para>
    /// </summary>
    /// <param name="source">The castable schema.</param>
    /// <returns>The source schema that cast to <see cref="Any"/>.</returns>
    /// <exception cref="InvalidCastException"/>
    private static Any AssertAny(ITLBSchema source)
    {
        if (source is not Any any)
        {
            throw new InvalidCastException(
                $"It's possible to cast only from a schema with type '{nameof(Any)}'. " +
                $"Object with type '{source.GetType().Name}' specified."
            );
        }

        return any;
    }
}