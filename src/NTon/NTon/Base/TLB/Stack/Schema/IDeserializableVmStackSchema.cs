namespace NTon.Base.TLB.Stack;

/// <summary>
/// Exposes a deserializable <see cref="IVmStackSchema"/>.
/// </summary>
/// <typeparam name="TSelf">The type that implements this interface.</typeparam>
public interface IDeserializableVmStackSchema<out TSelf> : IVmStackSchema
    where TSelf : IVmStackSchema
{
    /// <summary>
    /// Deserializes a new instance of this object from a <see cref="VmStackReader"/>.
    /// </summary>
    /// <param name="reader">The VM stack reader.</param>
    /// <returns>The deserialized object.</returns>
    /// <inheritdoc cref="VmStackReader.LoadSchema{T}" path="/exception"/>
    static abstract TSelf Deserialize(ref VmStackReader reader);
}