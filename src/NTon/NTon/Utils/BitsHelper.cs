using MissingValues;

namespace NTon.Utils;

public static class BitsHelper
{
    /// <summary>
    /// The number of bits in <see cref="byte"/> number.
    /// </summary>
    public const int BitsInByte = 8;

    /// <summary>
    /// The number of bytes in <see cref="byte"/> number.
    /// </summary>
    public const int BytesInByte = 1;

    /// <summary>
    /// The number of bits in <see cref="short"/> number.
    /// </summary>
    public const int BitsInShort = sizeof(short) * BitsInByte;

    /// <summary>
    /// The number of bytes in <see cref="short"/> number.
    /// </summary>
    public const int BytesInShort = BitsInShort / BitsInByte;

    /// <summary>
    /// The number of bits in <see cref="int"/> number.
    /// </summary>
    public const int BitsInInt = sizeof(int) * BitsInByte;

    /// <summary>
    /// The number of bytes in <see cref="int"/> number.
    /// </summary>
    public const int BytesInInt = BitsInInt / BitsInByte;

    /// <summary>
    /// The number of bits in <see cref="long"/> number.
    /// </summary>
    public const int BitsInLong = sizeof(long) * BitsInByte;

    /// <summary>
    /// The number of bytes in <see cref="long"/> number.
    /// </summary>
    public const int BytesInLong = BitsInLong / BitsInByte;

    /// <summary>
    /// The number of bits in <see cref="Int128"/> number.
    /// </summary>
    public const int BitsInInt128 = 128;

    /// <summary>
    /// The number of bytes in <see cref="Int128"/> number.
    /// </summary>
    public const int BytesInInt128 = BitsInInt128 / BitsInByte;

    /// <summary>
    /// The number of bits in <see cref="Int256"/> number.
    /// </summary>
    public const int BitsInInt256 = 256;

    /// <summary>
    /// The number of bytes in <see cref="Int256"/> number.
    /// </summary>
    public const int BytesInInt256 = BitsInInt256 / BitsInByte;

    /// <summary>
    /// Returns a bitmask to read the specified bit in a byte.
    /// A bitmask will be generated depending on the <paramref name="bitIndex"/> parameter.
    /// </summary>
    /// <param name="bitIndex">The bit index. Must be between 1 and 8.</param>
    /// <returns>The bitmask.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public static int GetReadBitMask(int bitIndex)
    {
        return bitIndex switch
        {
            8 => 0b10000000,
            7 => 0b1000000,
            6 => 0b100000,
            5 => 0b10000,
            4 => 0b1000,
            3 => 0b100,
            2 => 0b10,
            1 => 0b1,
            _ => throw new ArgumentOutOfRangeException(nameof(bitIndex), "Must be between 1 and 8."),
        };
    }

    /// <summary>
    /// Returns a bitmask to drop the left bits of a byte.
    /// </summary>
    /// <param name="count">The number of bits to drop.</param>
    /// <returns>The bitmask.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public static int GetLeftZeroMask(int count)
    {
        return count switch
        {
            0 => 0b11111111,
            1 => 0b01111111,
            2 => 0b00111111,
            3 => 0b00011111,
            4 => 0b00001111,
            5 => 0b00000111,
            6 => 0b00000011,
            7 => 0b00000001,
            8 => 0b00000000,
            _ => throw new ArgumentOutOfRangeException(nameof(count), "Must be between 0 and 8."),
        };
    }

    /// <summary>
    /// Calculates the size of a byte array needed to store a given number of bits.
    /// </summary>
    /// <param name="bitsCount">The number of bits.</param>
    /// <returns>First item - number of bytes. Second item - number of bits in the last byte of the array.</returns>
    public static (int, int) GetBytesArraySize(int bitsCount)
    {
        int bytesCount = Math.DivRem(bitsCount, BitsInByte, out int bitsLeft);

        if (bitsLeft > 0)
            bytesCount++;

        return (bytesCount, bitsLeft);
    }

    /// <summary>
    /// Calculates the size of a byte array needed to store a given number of bits.
    /// </summary>
    /// <param name="bitsCount">The number of bits.</param>
    /// <returns>The number of bytes.</returns>
    public static int GetBytesCount(int bitsCount)
    {
        int bytesCount = Math.DivRem(bitsCount, BitsInByte, out int bitsLeft);

        if (bitsLeft > 0)
            bytesCount++;

        return bytesCount;
    }

    /// <summary>
    /// Converts a <see cref="bool">bit</see> value to an <see cref="int"/>.
    /// </summary>
    /// <param name="bit">The bit value.</param>
    /// <returns>The integer value that represents the bit.</returns>
    public static int ToInt(this bool bit) => bit ? 1 : 0;
}