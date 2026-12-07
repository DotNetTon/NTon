using NTon.TLB;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// Exposes a VM stack schema.
/// </summary>
/// <remarks>
/// This schema can be (de)serialized from a <see cref="VmStack"/>.
/// </remarks>
public interface IVmStackSchema
{
    /// <summary>
    /// Serializes this schema to a <see cref="VmStackWriter"/>.
    /// </summary>
    /// <param name="writer">The VM stack writer.</param>
    /// <exception cref="VmStackWriter.StoreCell(ITLBSchema)"/>
    void Serialize(ref VmStackWriter writer);
}