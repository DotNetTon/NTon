namespace NTon.TL.Json;

/// <summary>
/// Defines a contract for polymorphic JSON deserialization that uses a type discriminator 
/// property to resolve the concrete type at runtime.
/// </summary>
public interface IJsonPolymorphicSchema
{
    /// <summary>
    /// Resolves the concrete .NET type from a discriminator string value.
    /// </summary>
    /// <remarks>
    /// This method is called by <see cref="PolymorphicSchemaJsonConverter{T}"/> after
    /// extracting the discriminator value from the JSON payload. It must be implemented
    /// by each concrete type to provide type resolution logic.
    /// </remarks>
    /// <param name="type">The discriminator value extracted from the JSON payload.</param>
    /// <returns>The concrete <see cref="Type"/> that corresponds to the discriminator value.</returns>
    /// <exception cref="System.Text.Json.JsonException">Thrown when the discriminator value does not map to a known type.</exception>
    static abstract Type ResolveType(string type);
}