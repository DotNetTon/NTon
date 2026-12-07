namespace NTon.Base.TLB.Stack;

/// <summary>
/// Represents a VM stack schema.
/// </summary>
/// <inheritdoc cref="IVmStackSchema"/>
public abstract record VmStackSchema : IVmStackSchema
{
    /// <summary>
    /// Initializes a new instance of the VM stack schema with empty parameters.
    /// </summary>
    public VmStackSchema() { }

#pragma warning disable IDE0060 // Remove unused parameter
    /// <summary>
    /// Initializes a new instance of the VM stack schema from data from a <see cref="VmStackReader"/>.
    /// </summary>
    /// <param name="reader">The VM stack reader.</param>
    /// <inheritdoc cref="VmStackReader.LoadSchema{T}" path="/exception"/>
    public VmStackSchema(ref VmStackReader reader) { }
#pragma warning restore IDE0060 // Remove unused parameter
    public abstract void Serialize(ref VmStackWriter writer);

    /// <inheritdoc cref="Serialize(ref VmStackWriter)"/>
    /// <returns>The VM stack writer that contains this serialized schema.</returns>
    public VmStackWriter Serialize()
    {
        VmStackWriter writer = new();
        Serialize(ref writer);

        return writer;
    }
}