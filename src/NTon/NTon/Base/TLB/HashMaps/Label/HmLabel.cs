using System.Diagnostics.CodeAnalysis;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Base.TLB.HashMaps;

/// <summary>
/// Represents a hashmap label.
/// </summary>
public abstract record HmLabel : ITLBSchema
{
    /// <summary>
    /// The number of bits that necessary to read the value of <see cref="Length"/>
    /// <para>Parameter 'm'.</para>
    /// </summary>
    public int BitsCount { get; }

    /// <summary>
    /// The number of bits of a label value.
    /// <para>Parameter 'n'.</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public int Length
    {
        get;
        protected init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(Length));

            field = value;
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HmLabel"/> class.
    /// </summary>
    /// <param name="keyInfo">The hashmap key information.</param>
    protected HmLabel(ref HmKey keyInfo) => BitsCount = keyInfo.BitsCount;
    public abstract int GetPayloadSize();
    public abstract void Serialize(ref CellBuilder builder);
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();

    /// <summary>
    /// Deserializes a hashmap label from a <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <param name="keyBuilder">The cell builder for the hashmap key.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <returns>The deserialized hashmap label.</returns>
    /// <inheritdoc cref="HmLabelShort(ref CellSlice, ref CellBuilder, ref HmKey)" path="/exception"/>
    /// <inheritdoc cref="HmLabelLong(ref CellSlice, ref CellBuilder, ref HmKey)" path="/exception"/>
    /// <inheritdoc cref="HmLabelSame(ref CellSlice, ref CellBuilder, ref HmKey)" path="/exception"/>
    public static HmLabel Deserialize(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo)
    {
        if (!slice.LoadBit())
            return new HmLabelShort(ref slice, ref keyBuilder, ref keyInfo);

        if (!slice.LoadBit())
            return new HmLabelLong(ref slice, ref keyBuilder, ref keyInfo);

        return new HmLabelSame(ref slice, ref keyBuilder, ref keyInfo);
    }

    /// <inheritdoc cref="Deserialize"/>
    /// <returns><inheritdoc cref="Length" path="/summary"/></returns>
    public static int DeserializeSlim(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo)
    {
        int bitsCount = keyInfo.BitsCount;

        if (!slice.LoadBit())
            return HmLabelShort.DeserializeSlim(ref slice, ref keyBuilder);

        if (!slice.LoadBit())
            return HmLabelLong.DeserializeSlim(ref slice, ref keyBuilder, bitsCount);

        return HmLabelSame.DeserializeSlim(ref slice, ref keyBuilder, bitsCount);
    }

    /// <summary>
    /// Selects a hashmap label for the specified list of keys.
    /// </summary>
    /// <param name="keys">The list of keys.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <returns>Selected hashmap label.</returns>
    /// <exception cref="ArgumentException"/>
    public static HmLabel Select(ReadOnlySpan<KeySlice> keys, ref HmKey keyInfo)
    {
        return keys.Length switch
        {
            0 => throw new ArgumentException("To select a Hashmap label, the key list cannot be empty.", nameof(keys)),
            1 => SelectForLeaf(keys[0], ref keyInfo),
            _ => SelectForFork(keys, ref keyInfo)
        };
    }

    /// <summary>
    /// Selects a hashmap label for a leaf hashmap node.
    /// </summary>
    /// <param name="firstItem">The first key of the list of keys.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <returns>Selected hashmap label.</returns>
    /// <inheritdoc cref="HmLabelShort(KeySlice, ref HmKey)" path="/exception"/>
    /// <inheritdoc cref="HmLabelLong(KeySlice, ref HmKey)" path="/exception"/>
    /// <inheritdoc cref="TrySameForLeaf(KeySlice, out HmLabelSame?)" path="/exception"/>
    private static HmLabel SelectForLeaf(KeySlice firstItem, ref HmKey keyInfo)
    {
        int bitsAvailable = firstItem.BitsAvailable;

        if (bitsAvailable == 0)
            return new HmLabelShort(KeySlice.Empty, ref keyInfo);

        int labelShortSize = HmLabelShort.CalculateSize(bitsAvailable);
        int labelSameSize = HmLabelSame.CalculateSize(ref keyInfo);

        if (labelShortSize <= labelSameSize)
            return new HmLabelShort(firstItem, ref keyInfo);

        if (TrySameForLeaf(firstItem, out HmLabelSame? sameLabel))
            return sameLabel;

        return new HmLabelLong(firstItem, ref keyInfo);
    }

    /// <summary>
    /// Selects a hashmap label for a fork hashmap node.
    /// </summary>
    /// <param name="keys">The list of keys.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <returns>Selected hashmap label.</returns>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="CellSliceException"/>
    /// <inheritdoc cref="HmLabelShort(KeySlice, ref HmKey)" path="/exception"/>
    /// <inheritdoc cref="HmLabelLong(KeySlice, ref HmKey)" path="/exception"/>
    /// <inheritdoc cref="TrySameForLeaf(KeySlice, out HmLabelSame?)" path="/exception"/>
    private static HmLabel SelectForFork(ReadOnlySpan<KeySlice> keys, ref HmKey keyInfo)
    {
        KeySlice firstItem = keys[0];
        int bitsAvailable = firstItem.BitsAvailable;

        if (bitsAvailable == 0)
            throw new ArgumentException("To select a Hashmap label, keys must have available bits.", nameof(keys));

        CellSlice firstItemSlice = firstItem.ToSlice();
        CellSlice lastItemSlice = keys[^1].ToSlice();
        bool sameLabelValue = firstItemSlice.PreloadBit();
        bool canUseSameLabel = true;
        int bitsUsed = 0;

        while (bitsAvailable-- > 0)
        {
            bool firstItemValue = firstItemSlice.LoadBit();
            bool lastItemValue = lastItemSlice.LoadBit();

            if (firstItemValue != lastItemValue)
                break;

            if (canUseSameLabel && sameLabelValue != firstItemValue)
                canUseSameLabel = false;

            bitsUsed++;
        }

        HmLabel label;
        int labelShortSize = HmLabelShort.CalculateSize(bitsUsed);

        if (canUseSameLabel)
        {
            int labelSameSize = HmLabelSame.CalculateSize(ref keyInfo);

            if (labelSameSize < labelShortSize)
                label = new HmLabelSame(sameLabelValue, bitsUsed, ref keyInfo);
            else
                label = new HmLabelShort(firstItem.Slice(bitsUsed), ref keyInfo);
        }
        else
        {
            int labelLongSize = HmLabelLong.CalculateSize(bitsUsed, ref keyInfo);
            KeySlice labelDataSlice = firstItem.Slice(bitsUsed);

            if (labelLongSize < labelShortSize)
                label = new HmLabelLong(labelDataSlice, ref keyInfo);
            else
                label = new HmLabelShort(labelDataSlice, ref keyInfo);
        }

        for (int i = 0, count = keys.Length; i < count; i++)
            keys[i].SkipBits(bitsUsed);

        return label;
    }

    /// <summary>
    /// Checks whether all the bits of the <paramref name="keySlice"/> have the same value.
    /// </summary>
    /// <param name="keySlice">The slice of the hashmap key.</param>
    /// <param name="label">The label of type <see cref="HmLabelSame"/> that contains the hashmap key.</param>
    /// <returns><see cref="bool">true</see> if whether all the bits of the <paramref name="keySlice"/> have the same value; otherwise, <see cref="bool">false</see>.</returns>
    private static bool TrySameForLeaf(KeySlice keySlice, [NotNullWhen(true)] out HmLabelSame? label)
    {
        label = null;

        CellSlice slice = keySlice.ToSlice();
        bool value = slice.LoadBit();
        int bitsAvailable = slice.BitsAvailable;

        // optimization - align to byte
        while (bitsAvailable-- > 0 && slice.BitsAreShifted)
        {
            if (slice.LoadBit() != value)
                return false;
        }

        if (bitsAvailable > 0)
        {
            byte byteValue = (byte)(value ? 0xFF : 0x00);

            while (bitsAvailable >= BitsHelper.BitsInByte)
            {
                bitsAvailable -= 8;

                if (slice.LoadUInt8() != byteValue)
                    return false;
            }

            while (bitsAvailable-- > 0)
            {
                if (slice.LoadBit() != value)
                    return false;
            }
        }

        HmKey hmKey = new(keySlice.BitsAvailable);
        label = new HmLabelSame(value, hmKey.Bits, ref hmKey);

        return true;
    }
}