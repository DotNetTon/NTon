using NTon.Utils;

namespace NTon;

internal readonly ref struct ByteArrayInfo
{
    /// <summary>
    /// The total number of bits that will be stored in the array.
    /// </summary>
    public int TotalBitsCount { get; }

    /// <summary>
    /// Number of bytes required to store <see cref="TotalBitsCount">bits</see>.
    /// </summary>
    public int BytesCount { get; }

    /// <summary>
    /// Number of bits in the last byte of the array.
    /// </summary>
    public int BitsLeft { get; }
    public ByteArrayInfo(int bitsCount)
    {
        TotalBitsCount = bitsCount;
        (BytesCount, BitsLeft) = BitsHelper.GetBytesArraySize(bitsCount);
    }
}