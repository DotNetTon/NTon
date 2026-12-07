namespace NTon.TLB.Cells;

public readonly record struct LevelMask
{
    /// <summary>
    /// The minimum level mask value.
    /// </summary>
    public const int Min = 0;

    /// <summary>
    /// The maximum level mask value.
    /// </summary>
    public const int Max = 3;

    /// <summary>
    /// The mask.
    /// </summary>
    public int Mask { get; }

    /// <summary>
    /// <para>The level.</para>
    /// <para>The number of bits needed to store <see cref="Mask"/> value.</para>
    /// </summary>
    public int Level { get; }

    /// <summary>
    /// <para>The hash index.</para>
    /// <para>The number of nonzero bits in <see cref="Mask"/> value.</para>
    /// </summary>
    public int HashIndex { get; }

    /// <summary>
    /// The number of hashes held by a cell with the given level mask.
    /// </summary>
    public int HashesCount => HashIndex + 1;

    private static readonly (int Level, int HashIndex)[] Precalc =
    [
        (0, 0), // 0: 00
        (1, 1), // 1: 01
        (2, 1), // 2: 10
        (2, 2)  // 3: 11
    ];
    public LevelMask(int mask)
    {
        ThrowIfMaskIsInvalid(mask);

        Mask = mask;
        (Level, HashIndex) = Precalc[mask];
    }
    public LevelMask Apply(LevelMask levelMask) => Apply(levelMask.Mask);
    public LevelMask Apply(int level) => level == 0 ? default : new(Mask & ((1 << level) - 1));
    public bool IsSignificant(int level) => level == 0 || ((Mask >> (level - 1)) & 1) != 0;
    public static int GetHashesCount(int mask)
    {
        ThrowIfMaskIsInvalid(mask);

        return Precalc[mask].HashIndex + 1;
    }
    private static void ThrowIfMaskIsInvalid(int mask)
    {
        if (mask is < Min or > Max)
            throw new ArgumentOutOfRangeException(nameof(mask), $"Should be between {Min} and {Max}.");
    }
    public static implicit operator LevelMask(int value) => new(value);
}