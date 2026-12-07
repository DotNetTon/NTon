using NTon.Utils;

namespace NTon.TLB;

/// <summary>
/// Represent a bits counter for a byte array.
/// </summary>
internal ref struct BitsCounter()
{
    /// <summary>
    /// The total data length in bytes.
    /// </summary>
    public int BytesLength { get; private init; }

    /// <summary>
    /// The total data length in bits.
    /// </summary>
    public int BitsLength { get; private init; }

    /// <summary>
    /// The bit index in the current byte.
    /// Starts from zero.
    /// </summary>
    public readonly int BitIndex => BitsHelper.BitsInByte - BitNumber;

    /// <summary>
    /// <para>The number of the bit in the current byte.</para>
    /// <para>Starts from <see cref="BitsHelper.BitsInByte"/>.</para>
    /// </summary>
    public int BitNumber { get; private set; } = BitsHelper.BitsInByte;

    /// <summary>
    /// The current byte index in the data.
    /// Starts from zero.
    /// </summary>
    public int ByteIndex { get; private set; }

    /// <summary>
    /// The number of bytes available for use (read/write).
    /// </summary>
    public readonly int BytesAvailable
    {
        get
        {
            if (BitsAvailable == 0)
                return 0;

            return BytesLength - ByteIndex;
        }
    }

    /// <summary>
    /// The number of bits available for use (read/write).
    /// </summary>
    public readonly int BitsAvailable => BitsLength - BitsUsed;

    /// <summary>
    /// The number of bits already used (read/write).
    /// </summary>
    public int BitsUsed { get; private set; }

    /// <summary>
    /// <see cref="bool">true</see> if the bit index is not in zero position.
    /// </summary>
    public readonly bool BitsAreShifted => BitNumber != BitsHelper.BitsInByte;

    /// <summary>
    /// Checks whether the specified number of bits is available for reading/writing.
    /// </summary>
    /// <param name="bitsCount">The number of bits.</param>
    /// <returns>Available or not.</returns>
    public readonly bool AreBitsAvailable(int bitsCount) => BitsAvailable >= bitsCount;

    /// <summary>
    /// Increments the bit counter.
    /// </summary>
    /// <param name="bitsCount">The number of bits to increment.</param>
    public void IncrBit(int bitsCount = 1)
    {
        if (bitsCount < BitNumber)
        {
            BitNumber -= bitsCount;
        }
        else if (bitsCount == BitNumber)
        {
            BitNumber = BitsHelper.BitsInByte;
            ByteIndex++;
        }
        else
        {
            ByteIndex += Math.DivRem(BitIndex + bitsCount, BitsHelper.BitsInByte, out int bitsLeft);
            BitNumber = BitsHelper.BitsInByte - bitsLeft;
        }

        BitsUsed += bitsCount;
    }

    /// <summary>
    /// Increments the byte counter.
    /// </summary>
    /// <param name="bytesCount">The number of bytes to increment.</param>
    /// <returns>The value of the byte counter before increment.</returns>
    public int IncrByte(int bytesCount = 1)
    {
        int byteIndex = ByteIndex;

        ByteIndex += bytesCount;
        BitsUsed += bytesCount * BitsHelper.BitsInByte;

        return byteIndex;
    }

    /// <summary>
    /// Increments the bit counter to <see cref="BitsLength"/>.
    /// </summary>
    public void IncrToEnd()
    {
        if (BitsLength <= 0)
            return;

        ByteIndex = BytesLength;
        BitsUsed = BitsLength;
        BitNumber = BitsHelper.BitsInByte - BitsLength % BitsHelper.BitsInByte;
    }
    public BitsCounter Clone(int bitsCount)
    {
        return new()
        {
            BytesLength = GetBytesCount(bitsCount),
            BitsLength = bitsCount,
            BitNumber = BitNumber,
            ByteIndex = ByteIndex,
            BitsUsed = BitsUsed
        };
    }
    public static BitsCounter FromBytes(int bytesCount)
    {
        return new()
        {
            BytesLength = bytesCount,
            BitsLength = bytesCount * BitsHelper.BitsInByte
        };
    }
    public static BitsCounter FromBits(int bitsCount)
    {
        return new()
        {
            BytesLength = GetBytesCount(bitsCount),
            BitsLength = bitsCount
        };
    }
    private static int GetBytesCount(int bitsCount)
    {
        // (bitsCount + BitsHelper.BitsInByte - 1) / BitsHelper.BitsInByte,
        return bitsCount / BitsHelper.BitsInByte;
    }
}