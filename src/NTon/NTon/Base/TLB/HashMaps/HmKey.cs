using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Base.TLB.HashMaps;

/// <summary>
/// Represents a hashmap key information.
/// </summary>
public readonly struct HmKey
{
    public const int MaxKeySize = Cell.MaxBitsCount;

    /// <summary>
    /// The size of a hashmap key in bits.
    /// </summary>
    public int Bits { get; }

    /// <summary>
    /// The number of bits needed to store a <see cref="Bits">key size</see>.
    /// </summary>
    public int BitsCount { get; }

    /// <summary>
    /// The size of a hashmap key in bytes.
    /// </summary>
    public int Bytes { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="HmKey"/> class.
    /// </summary>
    /// <param name="keySize">The size of a hashmap key in bits.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public HmKey(int keySize)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(keySize);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(keySize, MaxKeySize);

        if (keySize > 0)
        {
            Bits = keySize;
            BitsCount = keySize.GetBitsCount();
            Bytes = BitsHelper.GetBytesCount(keySize);
        }
    }
}