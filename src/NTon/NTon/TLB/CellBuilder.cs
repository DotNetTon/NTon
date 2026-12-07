using System.Buffers.Binary;
using System.Numerics;
using System.Text;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Exotic;
using NTon.Utils;
using NativeInt128 = System.Int128;
using NativeInt256 = MissingValues.Int256;
using NativeUInt128 = System.UInt128;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.TLB;

/// <summary>
/// The builder for cells.
/// </summary>
public ref struct CellBuilder : ICellStream
{
    public int BytesLength => _bitsCounter.BytesLength;
    public int BitsLength => _bitsCounter.BitsLength;
    public int BitIndex => _bitsCounter.BitIndex;
    public int BitNumber => _bitsCounter.BitNumber;
    public int ByteIndex => _bitsCounter.ByteIndex;
    public int BytesAvailable => _bitsCounter.BytesAvailable;
    public int BitsUsed => _bitsCounter.BitsUsed;
    public int BitsAvailable => _bitsCounter.BitsAvailable;
    public bool BitsAreShifted => _bitsCounter.BitsAreShifted;
    public int RefsCount => _refsCounter.RefsCount;
    public int RefIndex => _refsCounter.RefIndex;
    public int RefsAvailable => _refsCounter.RefsAvailable;

    /// <summary>
    /// The payload of a cell.
    /// </summary>
    internal readonly Span<byte> Payload;

    /// <summary>
    /// The references of a cell.
    /// </summary>
    internal readonly Span<Cell> Refs;
    private BitsCounter _bitsCounter;
    private RefsCounter _refsCounter;
    private bool _canStore = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="CellBuilder"/> class for creating a new cell.
    /// </summary>
    public CellBuilder() : this(
        new byte[Cell.PayloadSizeNeeded],
        Cell.MaxBitsCount,
        new Cell[Cell.MaxRefs]
    ) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="CellBuilder"/> class from specified payload and cell references.
    /// </summary>
    internal CellBuilder(Span<byte> payload, int bitsCount, Span<Cell> refs)
    {
        Payload = payload;
        Refs = refs;
        _bitsCounter = BitsCounter.FromBits(bitsCount);
        _refsCounter = new(refs.Length);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CellBuilder"/> class from specified payload, cell references, and counters.
    /// </summary>
    private CellBuilder(Span<byte> payload, Span<Cell> refs, BitsCounter bitsCounter, RefsCounter refsCounter)
    {
        Payload = payload;
        Refs = refs;
        _bitsCounter = bitsCounter;
        _refsCounter = refsCounter;
    }
    public bool AreBitsAvailable(int bitsCount) => _bitsCounter.AreBitsAvailable(bitsCount);
    public bool AreRefsAvailable(int refsCount) => _refsCounter.AreRefsAvailable(refsCount);

    /// <summary>
    /// Stores a single bit.
    /// </summary>
    /// <param name="value">The bit value to store.</param>
    /// <exception cref="CellBuilderException"/>
    public void StoreBit(bool value)
    {
        EnsureCanStore();
        EnsureBitsCapacity(1);

        ref byte currentByte = ref Payload[ByteIndex];
        currentByte = (byte)(currentByte << 1 | (value ? 1 : 0));

        _bitsCounter.IncrBit();
    }

    /// <summary>
    /// Stores multiple bits.
    /// </summary>
    /// <param name="value">The bit value to store.</param>
    /// <param name="count">Count of bits.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellBuilderException"/>
    public void StoreBits(bool value, int count)
    {
        EnsureCanStore();

        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (count <= 0)
            return;

        EnsureBitsCapacity(count);

        int left;

        if (BitsAreShifted)
        {
            left = Math.Min(count, BitNumber);
            ref byte currentByte1 = ref Payload[ByteIndex];
            int mask1 = (1 << left) - 1;

            count -= left;
            currentByte1 <<= left;
            currentByte1 = value ? (byte)(currentByte1 | mask1) : (byte)(currentByte1 & ~mask1);
            _bitsCounter.IncrBit(left);
        }

        if (count <= 0)
            return;

        int bytesCount = Math.DivRem(count, BitsHelper.BitsInByte, out left);

        if (bytesCount > 0)
        {
            Payload.Slice(ByteIndex, bytesCount).Fill(value ? (byte)0xFF : (byte)0x00);
            _bitsCounter.IncrByte(bytesCount);
        }

        if (left <= 0)
            return;

        ref byte currentByte2 = ref Payload[ByteIndex];
        int mask2 = (1 << left) - 1;

        if (value)
            currentByte2 = (byte)mask2;
        else
            currentByte2 &= (byte)~mask2;

        _bitsCounter.IncrBit(left);
    }

    /// <summary>
    /// Stores the byte array.
    /// </summary>
    /// <param name="source">The source bytes array.</param>
    /// <inheritdoc cref="StoreBytes(ReadOnlySpan{byte}, int)" path="/exception"/>
    public void StoreBytes(scoped ReadOnlySpan<byte> source)
        => StoreBytes(source, source.Length * BitsHelper.BitsInByte);

    /// <summary>
    /// Stores the specified number of bits of a byte array.
    /// <para>
    /// If the number of bits passed is less than the size of an array,
    /// the <u>right</u> bits of the value will be dropped.
    /// </para>
    /// </summary>
    /// <param name="source">The source bytes array.</param>
    /// <param name="bitsCount">Number of bits.</param>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellBuilderException"/>
    public void StoreBytes(scoped ReadOnlySpan<byte> source, int bitsCount)
    {
        EnsureCanStore();

        if (source.Length == 0)
            throw new ArgumentException("The buffer is too small. The size must be at least 1 byte.", nameof(source));

        ArgumentOutOfRangeException.ThrowIfLessThan(bitsCount, 1);

        EnsureBitsCapacity(bitsCount);

        ByteArrayInfo arrayInfo = new(bitsCount);

        if (source.Length < arrayInfo.BytesCount)
        {
            throw new ArgumentException(
                $"The buffer is too small. The size must be at least {arrayInfo.BytesCount} bytes.",
                nameof(source)
            );
        }

        InternalStoreBytes(source, arrayInfo);
    }

    /// <summary>
    /// Stores payload and references of specified cell.
    /// </summary>
    /// <param name="cell">The cell.</param>
    /// <exception cref="CellBuilderException"/>
    public void StoreSlice(Cell cell)
    {
        EnsureCanStore();

        int bitsCount = cell.BitsCount;
        int refsCount = cell.Refs.Count;

        EnsureBitsCapacity(bitsCount);
        EnsureRefsCapacity(refsCount);

        if (bitsCount > 0)
            InternalStoreBytes(cell.Payload.Span, new(bitsCount));

        cell.Refs.Span.CopyTo(Refs[RefIndex..]);
        _refsCounter.IncrRef(refsCount);
    }

    /// <summary>
    /// Stores payload and references of specified cell slice.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <param name="finalize">If it's <see cref="bool">true</see>, the <paramref name="slice"/> will be loaded to end.</param>
    /// <exception cref="CellBuilderException"/>
    public void StoreSlice(ref CellSlice slice, bool finalize = false)
    {
        EnsureCanStore();

        int bitsCount = slice.BitsAvailable;
        int refsCount = slice.RefsAvailable;

        EnsureBitsCapacity(bitsCount);
        EnsureRefsCapacity(refsCount);

        if (bitsCount > 0)
        {
            if (!BitsAreShifted && !slice.BitsAreShifted)
            {
                int bytesCount = bitsCount / BitsHelper.BitsInByte;
                if (bytesCount > 0)
                {
                    slice.Payload.Slice(slice.ByteIndex, bytesCount).CopyTo(Payload[ByteIndex..]);
                    _bitsCounter.IncrByte(bytesCount);
                }

                int bitsLeft = bitsCount % BitsHelper.BitsInByte;
                if (bitsLeft > 0)
                    InternalStoreByte(slice.Payload[slice.ByteIndex + bytesCount], bitsLeft, false);
            }
            else
            {
                int index = slice.ByteIndex;

                if (slice.BitsAreShifted)
                {
                    int firstBitsCount = slice.BitNumber;
                    byte value = slice.Payload[index++];
                    bool? leftShift = true;

                    if (bitsCount < firstBitsCount)
                    {
                        firstBitsCount = bitsCount;
                        value = (byte)((value & BitsHelper.GetLeftZeroMask(slice.BitIndex)) >> slice.BitNumber - bitsCount);
                        leftShift = null;
                    }

                    InternalStoreByte(value, firstBitsCount, leftShift);
                    bitsCount -= firstBitsCount;
                }

                if (bitsCount > 0)
                    InternalStoreBytes(slice.Payload[index..], new(bitsCount));
            }
        }

        if (refsCount > 0)
        {
            slice.Refs[slice.RefIndex..].CopyTo(Refs[RefIndex..]);
            _refsCounter.IncrRef(refsCount);
        }

        if (finalize)
            slice.SkipAll();
    }

    /// <summary>
    /// Stores payload and references of specified cell builder.
    /// </summary>
    /// <param name="builder">The cell builder.</param>
    /// <exception cref="CellBuilderException"/>
    public void StoreBuilder(ref CellBuilder builder)
    {
        EnsureCanStore();

        int bitsCount = builder.BitsUsed;
        int refsCount = builder.RefIndex;

        EnsureBitsCapacity(bitsCount);
        EnsureRefsCapacity(refsCount);

        if (bitsCount > 0)
            InternalStoreBytes(builder.Payload, new(bitsCount), true);

        builder.Refs[..refsCount].CopyTo(Refs[RefIndex..]); // TODO: need add tests
        _refsCounter.IncrRef(refsCount);
    }

    /// <summary>
    /// Stores the specified number of bits of an integer.
    /// <para>
    /// If the number of bits passed is less than the size of the passed integer,
    /// the <u>left</u> bits of the value will be dropped.
    /// </para>
    /// </summary>
    /// <param name="value">The integer to store.</param>
    /// <param name="bitsCount">Number of bits.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellBuilderException"/>
    public void StoreNumber<T>(T value, int bitsCount)
        where T : IBinaryInteger<T>
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <summary>
    /// Stores the specified number of bits of a signed integer.
    /// <para>
    /// If the number of bits passed is less than the size of the passed integer,
    /// the <u>left</u> bits of the value will be dropped.
    /// </para>
    /// </summary>
    /// <param name="value">The signed integer to store.</param>
    /// <inheritdoc cref="StoreNumber{T}(T, int)"/>
    public void StoreInt<T>(T value, int bitsCount)
        where T : IBinaryInteger<T>, ISignedNumber<T>
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <summary>
    /// Stores the specified number of bits of an unsigned integer.
    /// <para>
    /// If the number of bits passed is less than the size of the passed integer,
    /// the <u>left</u> bits of the value will be dropped.
    /// </para>
    /// </summary>
    /// <param name="value">The unsigned integer to store.</param>
    /// <inheritdoc cref="StoreNumber{T}(T, int)"/>
    public void StoreUInt<T>(T value, int bitsCount)
        where T : IBinaryInteger<T>, IUnsignedNumber<T>
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreInt"/>
    public void StoreInt8(sbyte value, int bitsCount = BitsHelper.BitsInByte)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreUInt"/>
    public void StoreUInt8(byte value, int bitsCount = BitsHelper.BitsInByte)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreInt"/>
    public void StoreInt16(short value, int bitsCount = BitsHelper.BitsInShort)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreUInt"/>
    public void StoreUInt16(ushort value, int bitsCount = BitsHelper.BitsInShort)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreInt"/>
    public void StoreInt32(int value, int bitsCount = BitsHelper.BitsInInt)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreUInt"/>
    public void StoreUInt32(uint value, int bitsCount = BitsHelper.BitsInInt)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreInt"/>
    public void StoreInt64(long value, int bitsCount = BitsHelper.BitsInLong)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreUInt"/>
    public void StoreUInt64(ulong value, int bitsCount = BitsHelper.BitsInLong)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreInt"/>
    public void StoreInt128(NativeInt128 value, int bitsCount = BitsHelper.BitsInInt128)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreUInt"/>
    public void StoreUInt128(NativeUInt128 value, int bitsCount = BitsHelper.BitsInInt128)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreInt"/>
    public void StoreInt256(NativeInt256 value, int bitsCount = BitsHelper.BitsInInt256)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <inheritdoc cref="StoreUInt"/>
    public void StoreUInt256(NativeUInt256 value, int bitsCount = BitsHelper.BitsInInt256)
        => InternalStoreNumber(ref value, ref bitsCount);

    /// <summary>
    /// Encodes a string and stores it as bytes.
    /// </summary>
    /// <param name="value">The string.</param>
    /// <param name="encoding">The encoding of the string.</param>
    /// <inheritdoc cref="StoreBytes(ReadOnlySpan{byte})" path="/exception"/>
    public void StoreString(string value, Encoding encoding)
    {
        if (value.Length == 0)
            return;

        StoreString((ReadOnlySpan<char>)value, encoding);
    }

    /// <param name="chars">The string's chars.</param>
    /// <inheritdoc cref="StoreString(string, Encoding)"/>
    public void StoreString(scoped ReadOnlySpan<char> chars, Encoding encoding)
    {
        if (chars.Length == 0)
            return;

        int bytesCount = encoding.GetByteCount(chars);
        Span<byte> buffer = stackalloc byte[bytesCount];

        StringUtils.ToBytes(chars, buffer, encoding);
        StoreBytes(buffer);
    }

    /// <summary>
    /// Stores a reference.
    /// </summary>
    /// <param name="cell">The reference.</param>
    /// <exception cref="CellBuilderException"/>
    public void StoreRef(Cell cell)
    {
        EnsureCanStore();
        EnsureRefsCapacity(1);

        Refs[RefIndex] = cell;
        _refsCounter.IncrRef();
    }

    /// <summary>
    /// Serializes the specified <see cref="ITLBSchema">TL-B schema</see> and
    /// stores payload and references to this <see cref="CellBuilder"/>.
    /// </summary>
    /// <param name="schema">The <see cref="ITLBSchema">TL-B schema</see>.</param>
    /// <inheritdoc cref="ITLBSchema.Serialize(ref CellBuilder)" path="/exception"/>
    public void StoreSchema(ITLBSchema schema) => schema.Serialize(ref this);

    /// <summary>
    /// Serializes the specified <see cref="ITLBSchema">TL-B schema</see> and
    /// stores payload and references to a new reference in this <see cref="CellBuilder"/>.
    /// </summary>
    /// <param name="schema">The <see cref="ITLBSchema">TL-B schema</see>.</param>
    /// <inheritdoc cref="ITLBSchema.Serialize(ref CellBuilder)" path="/exception"/>
    public void StoreRefSchema(ITLBSchema schema) => StoreRef(schema.ToCell());

    /// <summary>
    /// Checks writeability.
    /// If writing is not possible, an exception will be thrown.
    /// </summary>
    /// <exception cref="CellBuilderException"/>
    public void EnsureCanStore()
    {
        if (!_canStore)
        {
            throw new CellBuilderException(
                "The cell has already been built. Data storing is not possible.",
                ref this
            );
        }
    }

    /// <summary>
    /// Finishes cell construction.
    /// </summary>
    /// <param name="cellType">The type of cell.</param>
    /// <param name="levelMask">The level mask of cell.</param>
    /// <param name="hasHashes">Indicates that the cell should contain hashes.</param>
    /// <returns>The constructed cell.</returns>
    public Cell EndCell(
        CellType cellType = CellType.Ordinary,
        LevelMask levelMask = default,
        bool hasHashes = false
    )
    {
        return cellType switch
        {
            CellType.Ordinary => new Cell(ref this) { LevelMask = levelMask, HasHashes = hasHashes },
            CellType.Pruned => new PrunedCell(ref this) { LevelMask = levelMask, HasHashes = hasHashes },
            CellType.Library => new LibraryCell(ref this) { LevelMask = levelMask, HasHashes = hasHashes },
            CellType.MerkleProof => new MerkleProofCell(ref this) { LevelMask = levelMask, HasHashes = hasHashes },
            CellType.MerkleUpdate => new MerkleUpdateCell(ref this) { LevelMask = levelMask, HasHashes = hasHashes },
            _ => throw new CellBuilderException($"Unknown type '{cellType}' of a cell.", ref this),
        };
    }

    /// <summary>
    /// Clones this cell builder.
    /// </summary>
    /// <remarks>
    /// The payload and reference arrays will be copied.
    /// </remarks>
    /// <returns>Cloned cell builder.</returns>
    public CellBuilder Clone()
    {
        // TODO: need add tests
        byte[] payload = [.. Payload];
        Cell[] refs = Refs.Length > 0 ? [.. Refs] : [];

        return new CellBuilder(payload, refs, _bitsCounter, _refsCounter);
    }

    /// <summary>
    /// Clones this cell builder using specified buffers.
    /// </summary>
    /// <remarks>
    /// The payload and reference arrays will be copied to specified buffers.
    /// </remarks>
    /// <param name="payload">The new payload buffer.</param>
    /// <param name="refs">The new references buffer.</param>
    /// <returns>Cloned cell builder.</returns>
    public CellBuilder Clone(Span<byte> payload, Span<Cell> refs)
    {
        // TODO: need add tests
        Payload.CopyTo(payload);
        Refs.CopyTo(refs);

        return new CellBuilder(payload, refs, _bitsCounter, _refsCounter);
    }

    /// <summary>
    /// Finishes cell construction and returns a cell slice from it.
    /// </summary>
    /// <returns>A cell slice from a constructed cell.</returns>
    public CellSlice ToSlice()
    {
        int length = InternalEndCell();

        return new(Payload[..length], Refs[..RefIndex], BitsUsed);
    }

    /// <summary>
    /// Checks whether the specified number of bits is available for reading/writing.
    /// If free space is not available, an exception will be thrown.
    /// </summary>
    /// <param name="bitsCount">The number of bits.</param>
    /// <exception cref="CellBuilderException"/>
    private void EnsureBitsCapacity(int bitsCount)
    {
        if (!AreBitsAvailable(bitsCount))
        {
            throw new CellBuilderException(
                $"Not enough data. {BitsAvailable} bits are available from the {bitsCount} bits requested.",
                ref this
            );
        }
    }

    /// <summary>
    /// Checks whether the specified number of references is available for reading/writing.
    /// If free space is not available, an exception will be thrown.
    /// </summary>
    /// <exception cref="CellBuilderException"/>
    private void EnsureRefsCapacity(int refsCount)
    {
        if (!AreRefsAvailable(refsCount))
        {
            throw new CellBuilderException(
                $"The maximum number ({RefsCount}) of references has already been reached.",
                ref this
            );
        }
    }
    private void InternalStoreByte(byte value, int bitsCount, bool? shiftLeft = true)
    {
        int shift = BitsHelper.BitsInByte - bitsCount;
        ref byte currentByte = ref Payload[ByteIndex];

        if (shiftLeft.HasValue && bitsCount != BitsHelper.BitsInByte)
        {
            if (shiftLeft.Value)
                value &= (byte)BitsHelper.GetLeftZeroMask(shift);
            else
                value >>= shift;
        }

        if (BitsAreShifted)
        {
            if (bitsCount > BitNumber)
            {
                int rightShift = BitIndex - shift;
                int leftShift = BitsHelper.BitsInByte - rightShift;

                currentByte = (byte)(currentByte << BitNumber | value >> rightShift);
                Payload[ByteIndex + 1] = (byte)(value & BitsHelper.GetLeftZeroMask(leftShift));
            }
            else
            {
                currentByte = (byte)(currentByte << bitsCount | value);
            }
        }
        else
        {
            currentByte = value;
        }

        _bitsCounter.IncrBit(bitsCount);
    }
    private void InternalStoreBytes(
        scoped ReadOnlySpan<byte> source,
        ByteArrayInfo arrayInfo,
        bool shiftLeft = false
    )
    {
        if (arrayInfo.BytesCount == 1)
        {
            InternalStoreByte(
                source[0],
                arrayInfo.BitsLeft == 0 ? BitsHelper.BitsInByte : arrayInfo.BitsLeft,
                shiftLeft
            );

            return;
        }

        int count = arrayInfo.BytesCount;
        int byteIndex = ByteIndex;

        if (BitsAreShifted)
        {
            int bitOffset = BitNumber;
            int rightShift = BitIndex;
            int leftShift = BitsHelper.BitsInByte - rightShift;

            if (arrayInfo.BitsLeft != 0)
                count--;

            int sourceIndex = 0;
            int bytesInLong = BitsHelper.BytesInLong;

            while (count - sourceIndex >= bytesInLong)
            {
                ulong sourceBytes = BinaryPrimitives.ReadUInt64BigEndian(
                    source.Slice(sourceIndex, bytesInLong)
                );
                ulong carry = (ulong)(Payload[byteIndex] << bitOffset) << (BitsHelper.BitsInLong - BitsHelper.BitsInByte);
                ulong value = (sourceBytes >> rightShift) | carry;

                BinaryPrimitives.WriteUInt64BigEndian(
                    Payload.Slice(byteIndex, bytesInLong),
                    value
                );

                Payload[byteIndex + bytesInLong] = (byte)(
                    (byte)sourceBytes & BitsHelper.GetLeftZeroMask(leftShift)
                );

                sourceIndex += bytesInLong;
                byteIndex += bytesInLong;
            }

            for (; sourceIndex < count; sourceIndex++)
            {
                ref byte currentByte = ref Payload[byteIndex];

                currentByte = (byte)(currentByte << bitOffset | source[sourceIndex] >> rightShift);
                Payload[++byteIndex] = (byte)(source[sourceIndex] & BitsHelper.GetLeftZeroMask(leftShift));
            }

            _bitsCounter.IncrByte(count);

            if (arrayInfo.BitsLeft != 0)
                InternalStoreByte(source[count], arrayInfo.BitsLeft, shiftLeft);
        }
        else
        {
            if (arrayInfo.BitsLeft == 0)
            {
                source[..count].CopyTo(Payload[byteIndex..]);
                _bitsCounter.IncrByte(count);
            }
            else
            {
                count -= 1;
                source[..count].CopyTo(Payload[byteIndex..]);
                _bitsCounter.IncrByte(count);
                InternalStoreByte(source[count], arrayInfo.BitsLeft, shiftLeft);
            }
        }
    }
    private void InternalStoreNumber<T>(ref T value, ref int bitsCount)
        where T : IBinaryInteger<T>
    {
        int maxBitsCount = IntegerExtension<T>.BitsCount;

        if (bitsCount < 1 || bitsCount > maxBitsCount)
        {
            throw new ArgumentOutOfRangeException(nameof(bitsCount),
                bitsCount,
                $"Must be between 1 and {maxBitsCount}."
            );
        }

        EnsureCanStore();
        EnsureBitsCapacity(bitsCount);

        Span<byte> buffer = stackalloc byte[IntegerExtension<T>.BytesCount];

        if (bitsCount != maxBitsCount)
            value <<= maxBitsCount - bitsCount;

        value.WriteBigEndian(buffer);
        InternalStoreBytes(buffer, new(bitsCount));
    }

    /// <summary>
    /// Ends write to this builder.
    /// </summary>
    /// <returns>The number of bytes used.</returns>
    internal int InternalEndCell()
    {
        int length = ByteIndex;
        bool shifted = BitsAreShifted;

        if (_canStore)
        {
            _canStore = false;

            if (shifted)
            {
                ref byte currentByte = ref Payload[length];
                currentByte = (byte)((currentByte << BitNumber) + (1 << BitNumber - 1)); // set a bit at the end
            }
        }

        if (shifted)
            length++;

        return length;
    }
}