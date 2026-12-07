using System.Globalization;
using System.Numerics;
using MissingValues;

namespace NTon.Utils;

public static class IntegerExtension
{
    /// <summary>
    /// Calculates the number of bits needed to store a specified integer.
    /// </summary>
    /// <typeparam name="T">The type of the integer value.</typeparam>
    /// <param name="value">The integer value.</param>
    /// <returns>The number of bits needed to store that integer value.</returns>
    public static int GetBitsCount<T>(this T value)
        where T : IBinaryInteger<T>
        => value.GetShortestBitLength();

    /// <summary>
    /// Calculates the number of bytes needed to store a specified integer.
    /// </summary>
    /// <typeparam name="T">The type of the integer value.</typeparam>
    /// <param name="value">The integer value.</param>
    /// <returns>The number of bytes needed to store that integer value.</returns>
    public static int GetBytesCount<T>(this T value)
        where T : IBinaryInteger<T>
        => BitsHelper.GetBytesCount(value.GetBitsCount());

    /// <summary>
    /// Converts an integer value to its equivalent string representation.
    /// </summary>
    /// <typeparam name="T">The type of the integer value.</typeparam>
    /// <param name="value">The integer value.</param>
    /// <returns>The string representation of that integer value.</returns>
    public static string ToHex<T>(this T value)
        where T : INumberBase<T>
        => value.ToString("X", CultureInfo.InvariantCulture);

    /// <inheritdoc cref="IBinaryInteger{TSelf}.WriteBigEndian(Span{byte})"/>
    public static void WriteBigEndian<T>(this T value, Span<byte> destination)
        where T : IBinaryInteger<T>
        => value.WriteBigEndian(destination);

    /// <inheritdoc cref="IBinaryInteger{TSelf}.WriteLittleEndian(Span{byte})"/>
    public static void WriteLittleEndian<T>(this T value, Span<byte> destination)
        where T : IBinaryInteger<T>
        => value.WriteLittleEndian(destination);
}
public static class IntegerExtension<T>
    where T : IBinaryInteger<T>
{
    /// <summary>
    /// The number of bits needed to store this integer.
    /// </summary>
    public static int BitsCount { get; }

    /// <summary>
    /// The number of bytes needed to store this integer.
    /// </summary>
    public static int BytesCount { get; }
    static IntegerExtension() => (BitsCount, BytesCount) = InternalGetSizes();

    /// <inheritdoc cref="InternalGetSizes"/>
    public static (int, int) GetSizes() => (BitsCount, BytesCount);

    /// <inheritdoc cref="IBinaryInteger{TSelf}.ReadBigEndian(ReadOnlySpan{byte}, bool)"/>
    public static T ReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned) => T.ReadBigEndian(source, isUnsigned);

    /// <inheritdoc cref="IBinaryInteger{TSelf}.ReadLittleEndian(ReadOnlySpan{byte}, bool)"/>
    public static T ReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned) => T.ReadLittleEndian(source, isUnsigned);

    /// <summary>
    /// Retrieving a number of bits and bytes needed to store a given integer.
    /// </summary>
    /// <typeparam name="T">The type of the integer.</typeparam>
    /// <returns>The number of bits and bytes.</returns>
    private static (int, int) InternalGetSizes()
    {
        Type sourceType = typeof(T);

        if (sourceType == typeof(byte) || sourceType == typeof(sbyte))
            return (BitsHelper.BitsInByte, BitsHelper.BytesInByte);

        if (sourceType == typeof(short) || sourceType == typeof(ushort))
            return (BitsHelper.BitsInShort, BitsHelper.BytesInShort);

        if (sourceType == typeof(int) || sourceType == typeof(uint))
            return (BitsHelper.BitsInInt, BitsHelper.BytesInInt);

        if (sourceType == typeof(long) || sourceType == typeof(ulong))
            return (BitsHelper.BitsInLong, BitsHelper.BytesInLong);

        if (sourceType == typeof(Int128) || sourceType == typeof(UInt128))
            return (BitsHelper.BitsInInt128, BitsHelper.BytesInInt128);

        if (sourceType == typeof(Int256) || sourceType == typeof(UInt256))
            return (BitsHelper.BitsInInt256, BitsHelper.BytesInInt256);

        throw new NotSupportedException($"Cannot retrieve sizes of a number of type {sourceType.Name}.");
    }
}