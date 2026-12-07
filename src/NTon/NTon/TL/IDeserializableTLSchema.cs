namespace NTon.TL;

/// <summary>
/// Exposes a deserializable <see cref="ITLSchema"/>.
/// </summary>
public interface IDeserializableTLSchema : ITLSchema
{
    /// <summary>
    /// Deserializes a new instance of this TL schema from a <see cref="TLReader"/>.
    /// </summary>
    /// <param name="reader">The TL schema reader.</param>
    /// <returns>The deserialized TL schema.</returns>
    /// <exception cref="TLReaderException"/>
    static abstract IDeserializableTLSchema Deserialize(ref TLReader reader);
}