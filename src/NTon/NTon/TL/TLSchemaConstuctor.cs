namespace NTon.TL;

/// <summary>
/// Represents a constructor of a <see cref="IDeserializableTLSchema">TL schema</see> that will be initialized from data read from a <see cref="TLReader"/>.
/// </summary>
/// <param name="reader">The TL schema reader.</param>
/// <returns>The initialized object.</returns>
/// <exception cref="TLReaderException"/>
public delegate IDeserializableTLSchema TLSchemaConstuctor(ref TLReader reader);