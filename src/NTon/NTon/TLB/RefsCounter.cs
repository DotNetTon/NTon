using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// Represents a cell reference counter.
/// </summary>
/// <param name="refsCount"><inheritdoc cref="RefsCount" path="/summary"/></param>
/// <param name="startRef"><inheritdoc cref="RefIndex" path="/summary"/></param>
internal ref struct RefsCounter(int refsCount, int startRef = 0)
{
    /// <summary>
    /// The maximum number of <see cref="Cell">references</see>.
    /// </summary>
    public int RefsCount { get; } = refsCount;

    /// <summary>
    /// The current <see cref="Cell">cells</see> index in the reference array.
    /// Starts from zero.
    /// </summary>
    public int RefIndex { get; private set; } = startRef;

    /// <summary>
    /// The number of <see cref="Cell">references</see> available for use (read/write).
    /// </summary>
    public readonly int RefsAvailable => RefsCount - RefIndex;

    /// <summary>
    /// Checks whether the specified number of references is available for reading/writing.
    /// </summary>
    /// <param name="refsCount">The number of references.</param>
    /// <returns>Available or not.</returns>
    public readonly bool AreRefsAvailable(int refsCount) => RefsAvailable >= refsCount;

    /// <summary>
    /// Increments the reference counter.
    /// </summary>
    /// <param name="refsCount">The number of references to increment.</param>
    public void IncrRef(int refsCount = 1) => RefIndex += refsCount;

    /// <summary>
    /// Increments the reference counter to <see cref="RefsCount"/>.
    /// </summary>
    public void IncrToEnd() => RefIndex = RefsCount;
}