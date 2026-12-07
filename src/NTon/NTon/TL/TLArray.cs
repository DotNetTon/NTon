namespace NTon.TL;

/// <summary>
/// Represents a TL array.
/// </summary>
/// <seealso href="https://core.telegram.org/mtproto/serialize#base-types"/>
public static class TLArray
{
    /// <summary>
    /// The block size in TL.
    /// </summary>
    public const int BlockBytesSize = 4;

    /// <summary>
    /// Maximum length of a small array.
    /// </summary>
    public const byte MaxSmallArraySize = 0xFE;

    /// <summary>
    /// Bytes count of a small array header.
    /// </summary>
    public const byte SmallArraySizeLength = 1;

    /// <summary>
    /// Bytes count of a big array header.
    /// </summary>
    public const byte BigArraySizeLength = 4;

    /// <summary>
    /// Maximum length of a big array.
    /// </summary>
    public const int MaxArraySize = 0xFFFFFF;

    /// <summary>
    /// Calculate the size of a TL array.
    /// </summary>
    /// <param name="payloadSize">The length of payload in bytes.</param>
    /// <returns>The size of a TL array (minimum <see cref="BlockBytesSize"/> bytes).</returns>
    public static int GetSize(int payloadSize)
    {
        if (payloadSize == 0)
            return BlockBytesSize;

        int size = (
            payloadSize >= MaxSmallArraySize
                ? BigArraySizeLength
                : SmallArraySizeLength
        ) + payloadSize;

        return size + GetPadding(size);
    }
    public static int GetPadding(int size)
    {
        int remainder = size % BlockBytesSize;

        if (remainder == 0)
            return 0;

        return BlockBytesSize - remainder;
    }
}