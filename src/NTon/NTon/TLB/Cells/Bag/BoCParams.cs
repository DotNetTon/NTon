namespace NTon.TLB.Cells.Bag;

/// <summary>
/// The parameters for creating a <see cref="BoC"/>.
/// </summary>
/// <param name="withIndex">Param for <see cref="BoC.HasIndex"/>.</param>
/// <param name="withCrc">Param for <see cref="BoC.HasCrc32C"/>.</param>
/// <param name="withCache">Param for <see cref="BoC.HasCacheBits"/>.</param>
public readonly ref struct BoCParams(bool withIndex, bool withCrc, bool withCache)
{
    /// <summary>
    /// Param for <see cref="BoC.HasIndex"/>.
    /// </summary>
    public bool WithIndex { get; init; } = withIndex;

    /// <summary>
    /// Param for <see cref="BoC.HasCrc32C"/>.
    /// </summary>
    public bool WithCrc { get; init; } = withCrc;

    /// <summary>
    /// Param for <see cref="BoC.HasCacheBits"/>.
    /// </summary>
    public bool WithCache { get; init; } = withCache;
}