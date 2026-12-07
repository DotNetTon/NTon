using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using NTon.TLB.Cells;
using NTon.Utils;
using NativeInt128 = System.Int128;
using NativeInt256 = MissingValues.Int256;
using NativeUInt128 = System.UInt128;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.TLB;

/// <summary>
/// Reader for cells.
/// </summary>
public ref struct CellSlice : ICellStream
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
    public CellSliceContext? Context { get; }

    /// <summary>
    /// The payload of a cell.
    /// </summary>
    internal readonly ReadOnlySpan<byte> Payload;

    /// <summary>
    /// The references of a cell.
    /// </summary>
    internal readonly ReadOnlySpan<Cell> Refs;
    private BitsCounter _bitsCounter;
    private RefsCounter _refsCounter;

    /// <inheritdoc cref="Cell.BeginParse(ReadOnlySpan{byte}, ReadOnlySpan{Cell}, int?, CellSliceContext?)"/>
    internal CellSlice(
        ReadOnlySpan<byte> payload,
        ReadOnlySpan<Cell> refs,
        int bitsCount,
        CellSliceContext? context = null
    )
    {
        Payload = payload;
        Refs = refs;
        Context = context;
        _bitsCounter = BitsCounter.FromBits(bitsCount);
        _refsCounter = new(refs.Length);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CellSlice"/> from a specified cell.
    /// </summary>
    /// <param name="cell">The cell.</param>
    /// <param name="context">The deserializing TLB schema context.</param>
    public CellSlice(Cell cell, CellSliceContext? context = null)
        : this(cell.Payload.Span, cell.Refs.Span, cell.BitsCount, context) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="CellSlice"/> from a specified cell slice.
    /// </summary>
    /// <param name="slice">The cell slice to copy.</param>
    /// <param name="bitsCount">The number of bits to slice from the current bit of <paramref name="slice"/>.</param>
    /// <param name="refsCount">The number of references to slice from the current reference of <paramref name="slice"/>.</param>
    private CellSlice(scoped ref CellSlice slice, int bitsCount, int refsCount)
    {
        int startBit = slice.BitsUsed;
        int startRef = slice.RefIndex;

        Payload = slice.Payload;
        Refs = slice.Refs;
        Context = slice.Context;
        _bitsCounter = slice._bitsCounter.Clone(startBit + bitsCount);
        _refsCounter = new(startRef + refsCount, startRef);
    }
    public bool AreBitsAvailable(int bitsCount) => _bitsCounter.AreBitsAvailable(bitsCount);
    public bool AreRefsAvailable(int refsCount) => _refsCounter.AreRefsAvailable(refsCount);

    /// <summary>
    /// Skips a single bit.
    /// </summary>
    /// <exception cref="CellSliceException"/>
    public void SkipBit()
    {
        EnsureBitsCapacity(1);
        _bitsCounter.IncrBit();
    }

    /// <summary>
    /// Skips multiple bits.
    /// </summary>
    /// <param name="bitsCount">The number of bits to skip.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    public void SkipBits(int bitsCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bitsCount);

        if (bitsCount > 0)
        {
            EnsureBitsCapacity(bitsCount);
            _bitsCounter.IncrBit(bitsCount);
        }
    }

    /// <summary>
    /// Skips one or multiple references.
    /// </summary>
    /// <param name="refsCount">The number of references to skip.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    public void SkipRefs(int refsCount = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(refsCount);

        if (refsCount > 0)
        {
            EnsureRefsCapacity(refsCount);
            _refsCounter.IncrRef(refsCount);
        }
    }

    /// <summary>
    /// Skips all bits and references to the end of the slice.
    /// </summary>
    public void SkipAll()
    {
        _refsCounter.IncrToEnd();
        _bitsCounter.IncrToEnd();
    }

    /// <summary>
    /// Preloads a single bit.
    /// </summary>
    /// <returns>The preloaded bit.</returns>
    /// <exception cref="CellSliceException"/>
    public bool PreloadBit()
    {
        EnsureBitsCapacity(1);

        return (Payload[ByteIndex] & BitsHelper.GetReadBitMask(BitNumber)) != 0;
    }

    /// <summary>
    /// Preloads the specified number of bytes.
    /// </summary>
    /// <returns>The preloaded bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    public ReadOnlySpan<byte> PreloadBytes(int bytesCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bytesCount);

        int bitsCount = bytesCount * BitsHelper.BitsInByte;
        EnsureBitsCapacity(bitsCount);

        return InternalLoadBitsAsBytes(bitsCount);
    }

    /// <summary>
    /// Preloads bytes and fills it the buffer.
    /// </summary>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="CellSliceException"/>
    public void PreloadBytesTo(scoped Span<byte> buffer)
    {
        if (buffer.Length == 0)
        {
            throw new ArgumentException(
                "The buffer is too small. The size must be at least 1 byte.",
                nameof(buffer)
            );
        }

        int bitsCount = buffer.Length * BitsHelper.BitsInByte;
        ByteArrayInfo arrayInfo = new(bitsCount);

        EnsureBitsCapacity(bitsCount);
        InternalLoadBitsAsBytesTo(buffer, arrayInfo);
    }

    /// <summary>
    /// Preloads the specified number of bits and converts it to a byte array.
    /// </summary>
    /// <returns>The preloaded bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    public byte[] PreloadBitsAsBytes(int bitsCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitsCount);
        EnsureBitsCapacity(bitsCount);

        ByteArrayInfo arrayInfo = new(bitsCount);
        byte[] buffer = new byte[arrayInfo.BytesCount];

        InternalLoadBitsAsBytesTo(buffer, arrayInfo);

        return buffer;
    }

    /// <summary>
    /// Preloads the remaining bits and returns them as a byte array.
    /// </summary>
    /// <returns>The preloaded bytes.</returns>
    public byte[] PreloadBitsAsBytes()
    {
        ByteArrayInfo arrayInfo = new(BitsAvailable);
        byte[] buffer = new byte[arrayInfo.BytesCount];

        InternalLoadBitsAsBytesTo(buffer, arrayInfo);

        return buffer;
    }

    /// <summary>
    /// Preloads the specified number of bits and converts it to a byte array.
    /// </summary>
    /// <param name="destination">The buffer to receive the bits.</param>
    /// <param name="bitsCount">The number of bits to load.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    public void PreloadBitsAsBytesTo(scoped Span<byte> destination, int bitsCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitsCount);

        if (destination.Length == 0)
        {
            throw new ArgumentException(
                "The buffer is too small. The size must be at least 1 byte.",
                nameof(destination)
            );
        }

        EnsureBitsCapacity(bitsCount);

        ByteArrayInfo arrayInfo = new(bitsCount);

        if (destination.Length < arrayInfo.BytesCount)
        {
            throw new ArgumentException(
                $"The buffer is too small. The size must be at least {arrayInfo.BytesCount} bytes.",
                nameof(destination)
            );
        }

        InternalLoadBitsAsBytesTo(destination, arrayInfo);
    }

    /// <summary>
    /// Preloads the remaining bits and references and returns them as a <see cref="Cell"/>.
    /// </summary>
    /// <returns>The cell.</returns>
    public Cell PreloadAsCell()
    {
        int bitsCount = BitsAvailable;
        ReadOnlySpan<Cell> availableRefs = Refs[RefIndex..];

        if (bitsCount == 0 && availableRefs.Length == 0)
            return Cell.Empty;

        ByteArrayInfo arrayInfo = new(bitsCount);

        if (TrySliceBitsAsBytes(arrayInfo, out ReadOnlySpan<byte> bytes))
            return new Cell(bytes.ToArray(), availableRefs, bitsCount);

        byte[] payload = new byte[arrayInfo.BytesCount];
        InternalLoadBitsAsBytesTo(payload, arrayInfo);

        if (arrayInfo.BitsLeft != 0)
        {
            ref byte currentByte = ref payload[^1];
            int unusedBits = BitsHelper.BitsInByte - arrayInfo.BitsLeft;
            byte markerMask = (byte)(1 << (unusedBits - 1));
            byte tailMask = (byte)(markerMask - 1);

            currentByte = (byte)((currentByte & ~tailMask) | markerMask); // set a bit at the end
        }

        return new Cell(payload, availableRefs, bitsCount);
    }

    /// <summary>
    /// Preloads the specified number of bits and converts it to a signed integer.
    /// </summary>
    /// <param name="bitsCount">The number of bits to load.</param>
    /// <returns>The preloaded signed integer.</returns>
    /// <inheritdoc cref="LoadInt" path="/exception"/>
    public T PreloadInt<T>(int bitsCount)
        where T : IBinaryInteger<T>, ISignedNumber<T>
        => InternalLoadNumber<T>(ref bitsCount);

    /// <summary>
    /// Preloads the specified number of bits and converts it to an unsigned integer.
    /// </summary>
    /// <param name="bitsCount">The number of bits to load.</param>
    /// <returns>The preloaded unsigned integer.</returns>
    /// <inheritdoc cref="LoadInt" path="/exception"/>
    public T PreloadUInt<T>(int bitsCount)
        where T : IBinaryInteger<T>, IUnsignedNumber<T>
        => InternalLoadNumber<T>(ref bitsCount);

    /// <inheritdoc cref="PreloadUInt"/>
    public sbyte PreloadInt8(int bitsCount = BitsHelper.BitsInByte)
        => InternalLoadNumber<sbyte>(ref bitsCount);

    /// <inheritdoc cref="PreloadInt"/>
    public byte PreloadUInt8(int bitsCount = BitsHelper.BitsInByte)
        => InternalLoadNumber<byte>(ref bitsCount);

    /// <inheritdoc cref="PreloadInt"/>
    public short PreloadInt16(int bitsCount = BitsHelper.BitsInShort)
        => InternalLoadNumber<short>(ref bitsCount);

    /// <inheritdoc cref="PreloadUInt"/>
    public ushort PreloadUInt16(int bitsCount = BitsHelper.BitsInShort)
        => InternalLoadNumber<ushort>(ref bitsCount);

    /// <inheritdoc cref="PreloadInt"/>
    public int PreloadInt32(int bitsCount = BitsHelper.BitsInInt)
        => InternalLoadNumber<int>(ref bitsCount);

    /// <inheritdoc cref="PreloadUInt"/>
    public uint PreloadUInt32(int bitsCount = BitsHelper.BitsInInt)
        => InternalLoadNumber<uint>(ref bitsCount);

    /// <inheritdoc cref="PreloadInt"/>
    public long PreloadInt64(int bitsCount = BitsHelper.BitsInLong)
        => InternalLoadNumber<long>(ref bitsCount);

    /// <inheritdoc cref="PreloadUInt"/>
    public ulong PreloadUInt64(int bitsCount = BitsHelper.BitsInLong)
        => InternalLoadNumber<ulong>(ref bitsCount);

    /// <inheritdoc cref="PreloadInt"/>
    public NativeInt128 PreloadInt128(int bitsCount = BitsHelper.BitsInInt128)
        => InternalLoadNumber<NativeInt128>(ref bitsCount);

    /// <inheritdoc cref="PreloadUInt"/>
    public NativeUInt128 PreloadUInt128(int bitsCount = BitsHelper.BitsInInt128)
        => InternalLoadNumber<NativeUInt128>(ref bitsCount);

    /// <inheritdoc cref="PreloadInt"/>
    public NativeInt256 PreloadInt256(int bitsCount = BitsHelper.BitsInInt256)
        => InternalLoadNumber<NativeInt256>(ref bitsCount);

    /// <inheritdoc cref="PreloadUInt"/>
    public NativeUInt256 PreloadUInt256(int bitsCount = BitsHelper.BitsInInt256)
        => InternalLoadNumber<NativeUInt256>(ref bitsCount);

    /// <summary>
    /// Preloads the specified number of bits and converts it to a string.
    /// </summary>
    /// <returns>The preloaded value.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    public string PreloadString(int bitsCount, Encoding encoding)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bitsCount);

        if (bitsCount == 0)
            return string.Empty;

        EnsureBitsCapacity(bitsCount);

        ByteArrayInfo arrayInfo = new(bitsCount);

        if (TrySliceBitsAsBytes(arrayInfo, out ReadOnlySpan<byte> bytes))
            return encoding.GetString(bytes);

        Span<byte> buffer = stackalloc byte[arrayInfo.BytesCount];
        InternalLoadBitsAsBytesTo(buffer, arrayInfo);

        return encoding.GetString(buffer);
    }

    /// <summary>
    /// Preloads a reference.
    /// </summary>
    /// <returns>The preloaded reference.</returns>
    /// <exception cref="CellSliceException"/>
    public Cell PreloadRef()
    {
        EnsureRefsCapacity(1);

        return Refs[RefIndex];
    }

    /// <summary>
    /// Tries to preload a reference.
    /// </summary>
    /// <param name="cell">The preloaded reference.</param>
    /// <returns><see cref="bool">true</see> if the reference is preloaded; otherwise, <see cref="bool">false</see>.</returns>
    public bool TryPreloadRef([NotNullWhen(true)] out Cell? cell)
    {
        if (RefsAvailable > 0)
        {
            cell = Refs[RefIndex];

            return true;
        }

        cell = null;

        return false;
    }

    /// <summary>
    /// Loads a single bit.
    /// </summary>
    /// <returns>The loaded bit.</returns>
    /// <exception cref="CellSliceException"/>
    public bool LoadBit()
    {
        bool value = PreloadBit();
        _bitsCounter.IncrBit();

        return value;
    }

    /// <summary>
    /// Loads the specified number of bytes.
    /// </summary>
    /// <param name="bytesCount">The number of bytes to load.</param>
    /// <returns>The loaded bytes.</returns>
    /// <inheritdoc cref="PreloadBytes(int)" path="/exception"/>
    public ReadOnlySpan<byte> LoadBytes(int bytesCount)
    {
        ReadOnlySpan<byte> value = PreloadBytes(bytesCount);
        _bitsCounter.IncrByte(bytesCount);

        return value;
    }

    /// <summary>
    /// Loads bytes and fills it the buffer.
    /// </summary>
    /// <param name="buffer">The buffer to receive the bytes.</param>
    /// <inheritdoc cref="PreloadBytesTo(Span{byte})" path="/exception"/>
    public void LoadBytesTo(scoped Span<byte> buffer)
    {
        PreloadBytesTo(buffer);
        _bitsCounter.IncrByte(buffer.Length);
    }

    /// <summary>
    /// Loads the specified number of bits and converts it to a byte array.
    /// </summary>
    /// <param name="bitsCount">The number of bits to load.</param>
    /// <returns>The loaded bytes.</returns>
    /// <inheritdoc cref="PreloadBitsAsBytes(int)" path="/exception"/>
    public byte[] LoadBitsAsBytes(int bitsCount)
    {
        byte[] value = PreloadBitsAsBytes(bitsCount);
        _bitsCounter.IncrBit(bitsCount);

        return value;
    }

    /// <summary>
    /// Loads the remaining bits and returns them as a byte array.
    /// </summary>
    /// <returns>The loaded bytes.</returns>
    public byte[] LoadBitsAsBytes()
    {
        byte[] value = PreloadBitsAsBytes();
        _bitsCounter.IncrToEnd();

        return value;
    }

    /// <summary>
    /// Loads the specified number of bits and converts it to a byte array.
    /// </summary>
    /// <inheritdoc cref="PreloadBitsAsBytesTo(Span{byte}, int)"/>
    public void LoadBitsAsBytesTo(scoped Span<byte> destination, int bitsCount)
    {
        PreloadBitsAsBytesTo(destination, bitsCount);
        _bitsCounter.IncrBit(bitsCount);
    }

    /// <summary>
    /// Loads the remaining bits and references and returns them as a <see cref="Cell"/>.
    /// </summary>
    /// <returns>The cell.</returns>
    public Cell LoadAsCell()
    {
        Cell cell = PreloadAsCell();

        _refsCounter.IncrToEnd();
        _bitsCounter.IncrToEnd();

        return cell;
    }

    /// <summary>
    /// Loads the specified number of bits and converts it to an integer.
    /// </summary>
    /// <param name="bitsCount">The number of bits to load.</param>
    /// <returns>The loaded integer.</returns>
    /// <inheritdoc cref="InternalLoadNumberWithIncr{T}" path="/exception"/>
    public T LoadNumber<T>(int bitsCount)
        where T : IBinaryInteger<T>, IMinMaxValue<T>
        => InternalLoadNumberWithIncr<T>(ref bitsCount);

    /// <summary>
    /// Loads the specified number of bits and converts it to a signed integer.
    /// </summary>
    /// <returns>The loaded signed integer.</returns>
    /// <inheritdoc cref="LoadNumber{T}(int)"/>
    public T LoadInt<T>(int bitsCount)
        where T : IBinaryInteger<T>, ISignedNumber<T>
        => InternalLoadNumberWithIncr<T>(ref bitsCount);

    /// <summary>
    /// Loads the specified number of bits and converts it to an unsigned integer.
    /// </summary>
    /// <returns>The loaded unsigned integer.</returns>
    /// <inheritdoc cref="LoadNumber{T}(int)"/>
    public T LoadUInt<T>(int bitsCount)
        where T : IBinaryInteger<T>, IUnsignedNumber<T>
        => InternalLoadNumberWithIncr<T>(ref bitsCount);

    /// <inheritdoc cref="LoadInt"/>
    public sbyte LoadInt8(int bitsCount = BitsHelper.BitsInByte)
        => InternalLoadNumberWithIncr<sbyte>(ref bitsCount);

    /// <inheritdoc cref="LoadUInt"/>
    public byte LoadUInt8(int bitsCount = BitsHelper.BitsInByte)
        => InternalLoadNumberWithIncr<byte>(ref bitsCount);

    /// <inheritdoc cref="LoadInt"/>
    public short LoadInt16(int bitsCount = BitsHelper.BitsInShort)
        => InternalLoadNumberWithIncr<short>(ref bitsCount);

    /// <inheritdoc cref="LoadUInt"/>
    public ushort LoadUInt16(int bitsCount = BitsHelper.BitsInShort)
        => InternalLoadNumberWithIncr<ushort>(ref bitsCount);

    /// <inheritdoc cref="LoadInt"/>
    public int LoadInt32(int bitsCount = BitsHelper.BitsInInt)
        => InternalLoadNumberWithIncr<int>(ref bitsCount);

    /// <inheritdoc cref="LoadUInt"/>
    public uint LoadUInt32(int bitsCount = BitsHelper.BitsInInt)
        => InternalLoadNumberWithIncr<uint>(ref bitsCount);

    /// <inheritdoc cref="LoadInt"/>
    public long LoadInt64(int bitsCount = BitsHelper.BitsInLong)
        => InternalLoadNumberWithIncr<long>(ref bitsCount);

    /// <inheritdoc cref="LoadUInt"/>
    public ulong LoadUInt64(int bitsCount = BitsHelper.BitsInLong)
        => InternalLoadNumberWithIncr<ulong>(ref bitsCount);

    /// <inheritdoc cref="LoadInt"/>
    public NativeInt128 LoadInt128(int bitsCount = BitsHelper.BitsInInt128)
        => InternalLoadNumberWithIncr<NativeInt128>(ref bitsCount);

    /// <inheritdoc cref="LoadUInt"/>
    public NativeUInt128 LoadUInt128(int bitsCount = BitsHelper.BitsInInt128)
        => InternalLoadNumberWithIncr<NativeUInt128>(ref bitsCount);

    /// <inheritdoc cref="LoadUInt"/>
    public NativeInt256 LoadInt256(int bitsCount = BitsHelper.BitsInInt256)
        => InternalLoadNumberWithIncr<NativeInt256>(ref bitsCount);

    /// <inheritdoc cref="LoadUInt"/>
    public NativeUInt256 LoadUInt256(int bitsCount = BitsHelper.BitsInInt256)
        => InternalLoadNumberWithIncr<NativeUInt256>(ref bitsCount);

    /// <summary>
    /// Loads the specified number of bits and converts it to a string.
    /// </summary>
    /// <param name="bitsCount">The number of bits to load.</param>
    /// <param name="encoding">The character encoding.</param>
    /// <returns>The loaded value.</returns>
    /// <inheritdoc cref="PreloadString(int, Encoding)"/>
    public string LoadString(int bitsCount, Encoding encoding)
    {
        string value = PreloadString(bitsCount, encoding);
        _bitsCounter.IncrBit(bitsCount);

        return value;
    }

    /// <summary>
    /// Loads a reference.
    /// </summary>
    /// <returns>The loaded reference.</returns>
    /// <inheritdoc cref="PreloadRef()" path="/exception"/>
    public Cell LoadRef()
    {
        Cell cell = PreloadRef();
        _refsCounter.IncrRef();

        return cell;
    }

    /// <summary>
    /// Tries to load a reference.
    /// </summary>
    /// <param name="cell">The loaded reference.</param>
    /// <returns><see cref="bool">true</see> if the reference is loaded; otherwise, <see cref="bool">false</see>.</returns>
    public bool TryLoadRef([NotNullWhen(true)] out Cell? cell)
    {
        if (!TryPreloadRef(out cell))
            return false;

        _refsCounter.IncrRef();

        return true;
    }

    /// <summary>
    /// Deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from this slice.
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <returns>The deserialized schema.</returns>
    /// <inheritdoc cref="IDeserializableTLBSchema{T}.Deserialize(ref CellSlice)" path="/exception"/>
    public T Load<T>()
        where T : IDeserializableTLBSchema<T>
        => T.Deserialize(ref this);

    /// <summary>
    /// Loads a reference and deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from the loaded cell.
    /// <para>If a schema derived from type <see cref="TLBSchema"/>, the source cell will be settled to a deserialized instance.</para>
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <returns>The deserialized schema.</returns>
    /// <inheritdoc cref="IDeserializableTLBSchema{T}.Deserialize(ref CellSlice)" path="/exception"/>
    public T LoadRef<T>()
        where T : IDeserializableTLBSchema<T>
    {
        Cell cell = LoadRef();

        return Context is null ? T.Deserialize(cell) : Context.GetOrAddSchema<T>(cell);
    }

    /// <summary>
    /// Ends parsing this slice.
    /// If there are unloaded <see cref="ICellStream.BitsAvailable">bits</see> and
    /// <see cref="ICellStream.RefsAvailable">references</see> left in the slice, an exception will be thrown.
    /// </summary>
    /// <exception cref="CellSliceException"/>
    public void EndParse()
    {
        if (BitsAvailable > 0)
            throw new CellSliceException($"Cell payload not fully parsed. {BitsAvailable} bits left.", ref this);

        if (RefsAvailable > 0)
            throw new CellSliceException($"Not all cells are loaded. {RefsAvailable} cells left.", ref this);
    }

    /// <summary>
    /// Clones this cell slice.
    /// </summary>
    /// <returns>Cloned cell slice.</returns>
    public CellSlice Clone() => this; // "return this" clones this struct

    /// <summary>
    /// Get a slice from this cell slice.
    /// </summary>
    /// <param name="bitsCount">The number of bits to slice from the current bit position.</param>
    /// <param name="refsCount">The number of references to slice from the current reference position.</param>
    /// <param name="load">If <see cref="bool">true</see>, the specified number of bits and references will be added to the counters of this slice.</param>
    /// <returns>The cell slice.</returns>
    public CellSlice Slice(int bitsCount, int refsCount = 0, bool load = false)
    {
        EnsureBitsCapacity(bitsCount);
        EnsureRefsCapacity(refsCount);

        CellSlice slice = new(ref this, bitsCount, refsCount);

        if (load)
        {
            SkipBits(bitsCount);
            SkipRefs(refsCount);
        }

        return slice;
    }

    /// <summary>
    /// Checks whether the specified number of bits is available for reading/writing.
    /// If free space is not available, an exception will be thrown.
    /// </summary>
    /// <param name="bitsCount">The number of bits.</param>
    /// <exception cref="CellSliceException"/>
    private void EnsureBitsCapacity(int bitsCount)
    {
        if (!AreBitsAvailable(bitsCount))
        {
            throw new CellSliceException(
                $"Not enough data. {BitsAvailable} bits are available from the {bitsCount} bits requested.",
                ref this
            );
        }
    }

    /// <summary>
    /// Checks whether the specified number of references is available for reading/writing.
    /// If free space is not available, an exception will be thrown.
    /// </summary>
    /// <exception cref="CellSliceException"/>
    private void EnsureRefsCapacity(int refsCount)
    {
        if (!AreRefsAvailable(refsCount))
        {
            throw new CellSliceException(
                $"The maximum number ({RefsCount}) of references has already been reached.",
                ref this
            );
        }
    }
    private ReadOnlySpan<byte> InternalLoadBitsAsBytes(int bitsCount)
    {
        ByteArrayInfo arrayInfo = new(bitsCount);

        if (TrySliceBitsAsBytes(arrayInfo, out ReadOnlySpan<byte> bytes))
            return bytes;

        Span<byte> data = new byte[arrayInfo.BytesCount];
        InternalLoadBitsAsBytesTo(data, arrayInfo);

        return data;
    }
    private bool TrySliceBitsAsBytes(ByteArrayInfo arrayInfo, out ReadOnlySpan<byte> bytes)
    {
        if (!BitsAreShifted && arrayInfo.BitsLeft == 0)
        {
            bytes = Payload.Slice(ByteIndex, arrayInfo.BytesCount);

            return true;
        }

        bytes = ReadOnlySpan<byte>.Empty;

        return false;
    }
    private void InternalLoadBitsAsBytesTo(scoped Span<byte> buffer, ByteArrayInfo arrayInfo)
    {
        if (!BitsAreShifted)
        {
            Payload.Slice(ByteIndex, arrayInfo.BytesCount).CopyTo(buffer);

            if (arrayInfo.BitsLeft != 0)
                buffer[arrayInfo.BytesCount - 1] &= (byte)(0xFF << (BitsHelper.BitsInByte - arrayInfo.BitsLeft));

            return;
        }

        int sourceByteIndex = ByteIndex;
        int sourceByteEndIndex = sourceByteIndex + BitsHelper.BytesInLong;
        int bitOffset = BitIndex;
        int rightShift = BitNumber;
        int destinationByteIndex = 0;
        int lastFullBlockStart = arrayInfo.BytesCount - BitsHelper.BytesInLong;

        while (destinationByteIndex <= lastFullBlockStart && sourceByteEndIndex < Payload.Length)
        {
            ulong source = BinaryPrimitives.ReadUInt64BigEndian(
                Payload.Slice(sourceByteIndex, BitsHelper.BytesInLong)
            );
            ulong value = (source << bitOffset) | ((ulong)Payload[sourceByteEndIndex] >> rightShift);

            BinaryPrimitives.WriteUInt64BigEndian(
                buffer.Slice(destinationByteIndex, BitsHelper.BytesInLong),
                value
            );

            sourceByteIndex = sourceByteEndIndex;
            sourceByteEndIndex += BitsHelper.BytesInLong;
            destinationByteIndex += BitsHelper.BytesInLong;
        }

        while (destinationByteIndex < arrayInfo.BytesCount)
        {
            byte value = (byte)(Payload[sourceByteIndex] << bitOffset);

            if (sourceByteIndex + 1 < Payload.Length)
                value |= (byte)(Payload[sourceByteIndex + 1] >> rightShift);

            buffer[destinationByteIndex++] = value;
            sourceByteIndex++;
        }

        if (arrayInfo.BitsLeft != 0)
            buffer[arrayInfo.BytesCount - 1] &= (byte)(0xFF << (BitsHelper.BitsInByte - arrayInfo.BitsLeft));
    }

    /// <inheritdoc cref="InternalLoadNumber"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T InternalLoadNumberWithIncr<T>(ref int bitsCount)
        where T : IBinaryInteger<T>
    {
        T value = InternalLoadNumber<T>(ref bitsCount);
        _bitsCounter.IncrBit(bitsCount);

        return value;
    }

    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <inheritdoc cref="EnsureBitsCapacity" path="/exception"/>
    private T InternalLoadNumber<T>(ref int bitsCount)
        where T : IBinaryInteger<T>
    {
        int maxBitsCount = IntegerExtension<T>.BitsCount;

        if (bitsCount < 1 || bitsCount > maxBitsCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bitsCount),
                bitsCount,
                $"Must be between 1 and {maxBitsCount}."
            );
        }

        EnsureBitsCapacity(bitsCount);

        ByteArrayInfo arrayInfo = new(bitsCount);
        Span<byte> buffer = stackalloc byte[IntegerExtension<T>.BytesCount];

        InternalLoadBitsAsBytesTo(buffer, arrayInfo);

        if (BitConverter.IsLittleEndian)
            buffer.Reverse();

        ref byte sourceRef = ref MemoryMarshal.GetReference(buffer);
        T value = Unsafe.ReadUnaligned<T>(ref sourceRef);

        if (bitsCount != maxBitsCount)
            value >>= maxBitsCount - bitsCount;

        return value;
    }
}