using System.Diagnostics.CodeAnalysis;
using System.Text;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// Exposes a variable size last-in-first-out (LIFO) collection of instances of the <see cref="IVmStackValue"/>
/// </summary>
public interface IVmStackValueCollection : IReadOnlyCollection<IVmStackValue>
{
    /// <inheritdoc cref="Stack{T}.Contains"/>
    bool Contains(IVmStackValue item);

    /// <inheritdoc cref="Stack{T}.Peek"/>
    IVmStackValue Peek();

    /// <summary>
    /// Gets without removing it, check and returns the object at the top of the <see cref="IVmStackValueCollection"/>.
    /// <para>If the stack value is of type <see cref="{T}"/>, it will be returned; otherwise, an exception will be thrown.</para>
    /// </summary>
    /// <typeparam name="T">The required type for the stack value to be returned.</typeparam>
    /// <returns>The object at the top of the <see cref="IVmStackValueCollection"/>.</returns>
    /// <exception cref="InvalidOperationException"/>
    T Peek<T>() where T : IVmStackValue;

    /// <summary>
    /// Gets without removing, check and returns the object at the top of the <see cref="IVmStackValueCollection"/>.
    /// <para>
    /// If the stack value is of type <see cref="VmValueNull"/>, null will be returned.
    /// If the stack value is not of type <see cref="VmValueNull"/> and is of type <see cref="{T}"/>,
    /// it will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <typeparam name="T">The required type for the stack value to be returned.</typeparam>
    /// <returns>The object removed from the top of the <see cref="IVmStackValueCollection"/>.</returns>
    /// <exception cref="InvalidOperationException"/>
    T? PeekMaybe<T>() where T : IVmStackValue;

    /// <inheritdoc cref="Stack{T}.Pop"/>
    IVmStackValue Pop();

    /// <summary>
    /// Removes, check and returns the object at the top of the <see cref="IVmStackValueCollection"/>.
    /// <para>If the stack value is of type <see cref="{T}"/>, it will be returned; otherwise, an exception will be thrown.</para>
    /// </summary>
    /// <typeparam name="T">The required type for the stack value to be returned.</typeparam>
    /// <returns>The object removed from the top of the <see cref="IVmStackValueCollection"/>.</returns>
    /// <exception cref="InvalidOperationException"/>
    T Pop<T>() where T : IVmStackValue;

    /// <summary>
    /// Removes, check and returns the object at the top of the <see cref="IVmStackValueCollection"/>.
    /// <para>
    /// If the stack value is of type <see cref="VmValueNull"/>, null will be returned.
    /// If the stack value is not of type <see cref="VmValueNull"/> and is of type <see cref="{T}"/>,
    /// it will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <typeparam name="T">The required type for the stack value to be returned.</typeparam>
    /// <returns>The object removed from the top of the <see cref="IVmStackValueCollection"/>.</returns>
    /// <exception cref="InvalidOperationException"/>
    T? PopMaybe<T>() where T : IVmStackValue;

    /// <inheritdoc cref="Stack{T}.Push"/>
    void Push(IVmStackValue item);

    /// <inheritdoc cref="Stack{T}.Clear"/>
    void Clear();

    /// <inheritdoc cref="Stack{T}.CopyTo"/>
    void CopyTo(IVmStackValue[] array, int arrayIndex);

    /// <inheritdoc cref="Stack{T}.EnsureCapacity"/>
    int EnsureCapacity(int capacity);

    /// <inheritdoc cref="Stack{T}.ToArray"/>
    IVmStackValue[] ToArray();

    /// <inheritdoc cref="Stack{T}.TrimExcess"/>
    void TrimExcess();

    /// <inheritdoc cref="Stack{T}.TryPeek"/>
    bool TryPeek([MaybeNullWhen(false)] out IVmStackValue result);

    /// <inheritdoc cref="Stack{T}.TryPop"/>
    bool TryPop([MaybeNullWhen(false)] out IVmStackValue result);

    /// <summary>
    /// Begins parse this VM stack value collection.
    /// <para>Will be created the <see cref="VmStackReader"/> from this VM stack value collection.</para>.
    /// </summary>
    /// <returns>The <see cref="VmStackReader"/> that was created from this VM stack value collection.</returns>
    VmStackReader BeginParse();

    /// <summary>
    /// Deserializes the specified <see cref="IDeserializableVmStackSchema{T}">schema</see> from this VM stack value collection.
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <returns>The deserialized schema.</returns>
    /// <inheritdoc cref="VmStackReader.Load{T}" path="/exception"/>
    T LoadVmStackSchema<T>() where T : IDeserializableVmStackSchema<T>;

    /// <inheritdoc cref="VmStackReader.Load{T}"/>
    T LoadTLBSchema<T>() where T : IDeserializableTLBSchema<T>;

    /// <inheritdoc cref="VmStackReader.LoadString(Encoding)"/>
    string LoadString(Encoding encoding);

    /// <summary>
    /// Clones this VM stack value collection with the values in reverse order.
    /// </summary>
    /// <returns>The cloned VM stack value collection.</returns>
    IVmStackValueCollection CloneReverse();
}