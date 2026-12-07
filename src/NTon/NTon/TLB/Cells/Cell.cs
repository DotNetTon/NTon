using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TLB.Cells;

/// <summary>
/// A cell represents a data structure on the TON Blockchain.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/serialization/cells"/>
[BytesJsonConverter<Cell>]
public class Cell : IBytesConvertible<Cell>, IEquatable<Cell>
{
    /// <summary>
    /// The number of bytes required to store a cell of <see cref="MaxBitsCount">maximum size in bits</see>.
    /// </summary>
    public const int PayloadSizeNeeded = 128;

    /// <summary>
    /// The maximum number of bits that a cell can contain.
    /// </summary>
    public const int MaxBitsCount = 1023;

    /// <summary>
    /// The number of bytes that can be stored in a cell.
    /// <para>
    /// Since 128 bytes require 1024 bits to store, and a cell can only hold 1023 bits,
    /// this value is reduced by 1 byte from the <see cref="PayloadSizeNeeded"/> value.
    /// </para>
    /// </summary>
    public const int MaxBytesCount = PayloadSizeNeeded - 1;

    /// <summary>
    /// The maximum number of references that a cell can contain.
    /// </summary>
    public const int MaxRefs = 4;

    /// <summary>
    /// The number of bytes required to store a cell's descriptors.
    /// </summary>
    public const int DescriptorsSize = 2;

    /// <summary>
    /// The number of bytes required to store a cell's depth.
    /// </summary>
    public const int DepthSize = 2;

    /// <summary>
    /// The maximum depth of a cell. 
    /// </summary>
    public const int MaxDepth = 1024;

    /// <summary>
    /// The maximum buffer size to serialize a cell for hashing.
    /// </summary>
    private const int MaxBufferSize =
        DescriptorsSize + // descriptors
        PayloadSizeNeeded + // max payload length in bytes
        MaxRefs * DepthSize + // max refs depth size in bytes
        MaxRefs * Hash.BytesSize * 2; // max refs hashes size in bytes

    /// <summary>
    /// The cell without payload and references.
    /// </summary>
    public static Cell Empty { get; } = new(ReadOnlyMemory<byte>.Empty, ReadOnlySpan<Cell>.Empty, 0);

    /// <summary>
    /// The type of the cell.
    /// </summary>
    public virtual CellType Type
    {
        get;
        init
        {
            field = value;
            IsExotic = value != CellType.Ordinary;
        }
    } = CellType.Ordinary;

    /// <summary>
    /// The flag indicates that this cell is exotic.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/exotic-cells"/>
    public virtual bool IsExotic { get; private init; }

    /// <summary>
    /// The flag indicates that the cell has hashes stored in a cell header.
    /// </summary>
    public bool HasHashes { get; init; }

    /// <summary>
    /// The level mask of the cell.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/cell-boc#cell-level"/>
    public LevelMask LevelMask { get; init; }

    /// <summary>
    /// The flag indicates that the cell has a <see cref="BitsCount">number of bits</see> that is not a multiple of 8.
    /// </summary>
    public bool IsAugmented { get; }

    /// <summary>
    /// The number of bits of the cell.
    /// </summary>
    public int BitsCount { get; }

    /// <summary>
    /// The payload of the cell.
    /// </summary>
    [JsonIgnore]
    public ReadOnlyMemory<byte> Payload { get; }

    /// <summary>
    /// The references of the cell.
    /// </summary>
    [JsonIgnore]
    public readonly CellRefs Refs;

    /// <summary>
    /// The index in <see cref="BoC.RootCells">BoC</see> of the cell.
    /// </summary>
    internal int Index { get; set; }

    private readonly int _hashCode;
    private CellHashes _hashes;

    /// <summary>
    /// Initializes a new instance of the <see cref="Cell"/> class from specified payload and cell references.
    /// </summary>
    /// <param name="payload">The payload of a cell.</param>
    /// <param name="refs">The references of a cell. If not specified, an empty array will be used.</param>
    /// <param name="bitsCount">
    /// The number of bits of the <paramref name="payload"/>.
    /// If not specified, it will be calculated from the size of the <paramref name="payload"/>.
    /// </param>
    /// <inheritdoc cref="ValidateBitsCount"/>
    public Cell(ReadOnlyMemory<byte> payload, ReadOnlySpan<Cell> refs = default, int? bitsCount = null)
    {
        ValidatePayload(payload.Length, nameof(payload));
        ValidateRefs(refs.Length, nameof(refs));

        int validBitsCount = ValidateBitsCount(payload.Length, bitsCount);
        int leftBits = validBitsCount % BitsHelper.BitsInByte;
        bool isAugmented = leftBits != 0;

        if (isAugmented)
        {
            byte lastByte = payload.Span[^1];
            byte markerMask = (byte)(1 << (BitsHelper.BitsInByte - leftBits - 1));

            if ((lastByte & markerMask) == 0)
            {
                byte expected = (byte)(lastByte | markerMask);

                throw new ArgumentException(
                    $"Augmented cell marker bit is missing. " +
                    $"Last byte is 0x{lastByte:X2} ({lastByte:D}), expected 0x{expected:X2} ({expected:D}).",
                    nameof(payload)
                );
            }

            byte tailMask = (byte)(markerMask - 1);

            if ((lastByte & tailMask) != 0)
            {
                byte expected = (byte)(lastByte & ~tailMask);

                throw new ArgumentException(
                    $"The payload contains non-zero bits beyond the specified bits count. " +
                    $"Last byte is 0x{lastByte:X2} ({lastByte:D}), expected 0x{expected:X2} ({expected:D}).",
                    nameof(payload)
                );
            }
        }

        IsAugmented = isAugmented;
        BitsCount = validBitsCount;
        Payload = payload;
        Refs = new(refs);
        _hashCode = ComputeHashCode();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Cell"/> class from a cell builder.
    /// </summary>
    /// <param name="builder">The cell builder.</param>
    internal Cell(ref CellBuilder builder)
    {
        int length = builder.InternalEndCell();

        IsAugmented = builder.BitsAreShifted;
        BitsCount = builder.BitsUsed;
        Payload = length > 0 ? builder.Payload[..length].ToArray() : ReadOnlyMemory<byte>.Empty;
        Refs = builder.RefIndex > 0 ? new CellRefs(builder.Refs[..builder.RefIndex]) : default;
        _hashCode = ComputeHashCode();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Cell"/> class from a cell deserializer.
    /// </summary>
    /// <param name="cellInfo">The cell deserializer.</param>
    internal Cell(CellMetaData cellInfo)
    {
        HasHashes = cellInfo.HasHashes;
        LevelMask = cellInfo.LevelMask;
        IsAugmented = cellInfo.IsAugmented;
        BitsCount = cellInfo.BitsCount;
        Payload = cellInfo.Payload;
        Refs = cellInfo.Refs;
        _hashes = cellInfo.Hashes;
        _hashCode = ComputeHashCode();
    }

    /// <summary>
    /// Returns a depth of the cell.
    /// </summary>
    /// <param name="levelMask">The necessary level mask.</param>
    /// <returns>The depth of the cell.</returns>
    public virtual short GetDepth(LevelMask levelMask = default)
        => GetDepthByIndex(LevelMask.Apply(levelMask).HashIndex);

    /// <summary>
    /// Returns a depth of the cell by <see cref="LevelMask.HashIndex">hash index</see>.
    /// </summary>
    /// <param name="hashIndex">The needed <see cref="LevelMask.HashIndex">hash index</see>.</param>
    /// <returns>The depth of the cell.</returns>
    protected virtual short GetDepthByIndex(int hashIndex)
    {
        if (!_hashes.Calculated)
            CalculateHashes();

        return _hashes.GetDepth(hashIndex);
    }

    /// <summary>
    /// Returns a SHA256 hash of the cell.
    /// </summary>
    /// <param name="levelMask">The necessary level mask.</param>
    /// <returns>The SHA256 hash of the cell.</returns>
    /// <seealso href="https://docs.ton.org/develop/data-formats/cell-boc#standard-cell-representation-hash-calculation"/>
    public virtual Hash GetHash(LevelMask levelMask = default)
        => GetHashByIndex(LevelMask.Apply(levelMask).HashIndex);

    /// <summary>
    /// Returns a SHA256 hash of the cell by <see cref="LevelMask.HashIndex">hash index</see>.
    /// </summary>
    /// <param name="hashIndex">The needed <see cref="LevelMask.HashIndex">hash index</see>.</param>
    /// <returns>The SHA256 hash of the cell.</returns>
    protected virtual Hash GetHashByIndex(int hashIndex)
    {
        if (!_hashes.Calculated)
            CalculateHashes();

        return _hashes.GetHash(hashIndex);
    }

    /// <summary>
    /// Returns a number of bytes required to store the cell.
    /// </summary>
    /// <param name="cellNumSizeBytes">The number of bytes needed to store the number of cells. It's a <see cref="BoC.CellNumSizeBytes">BoC parameter</see>.</param>
    /// <returns>The number of bytes required to store the cell.</returns>
    public int GetSerializedSize(int cellNumSizeBytes)
    {
        return
            DescriptorsSize // descriptors
            + (HasHashes ? LevelMask.HashesCount * CellHashes.EntrySize : 0) // hashes and depths
            + Payload.Length // payload length
            + Refs.Count * cellNumSizeBytes; // refs index
    }

    /// <summary>
    /// Serializes the cell to the <see cref="BoCWriter"/>.
    /// </summary>
    /// <param name="writer">The BoC writer.</param>
    /// <param name="cellNumSizeBytes">The number of bytes needed to store the number of cells. It's a <see cref="BoC.CellNumSizeBytes">BoC parameter</see>.</param>
    public void Serialize(ref BoCWriter writer, int cellNumSizeBytes)
    {
        SerializeDescriptors(ref writer, LevelMask.Mask, HasHashes);
        writer.Write(Payload.Span);
        SerializeRefs(ref writer, cellNumSizeBytes);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BoC"/> class with a single root cell from this cell.
    /// </summary>
    /// <param name="flags">The parameters for creating a <see cref="BoC"/>.</param>
    /// <returns>The new instance of the <see cref="BoC"/> class with a single root cell.</returns>
    /// <exception cref="BoCException"/>
    public BoC ToBoC(BoCParams flags = default) => new(this, flags);

    /// <summary>
    /// Deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from this cell.
    /// </summary>
    /// <remarks>
    /// If a schema derived from type <see cref="TLBSchema"/>, the source cell will be settled to a deserialized instance.
    /// </remarks>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <param name="context">The deserializing TLB schema context.</param>
    /// <returns>The deserialized schema.</returns>
    /// <inheritdoc cref="IDeserializableTLBSchema{TSelf}.Deserialize(ref CellSlice)" path="/exception"/>
    public T Load<T>(CellSliceContext? context = null)
        where T : IDeserializableTLBSchema<T>
        => T.Deserialize(this, context);

    /// <summary>
    /// Begin to parse this cell.
    /// <para>Will be created the <see cref="CellSlice"/> from this cell.</para>
    /// </summary>
    /// <param name="context">The deserializing TLB schema context.</param>
    /// <returns>The <see cref="CellSlice"/> that was created from this cell.</returns>
    public virtual CellSlice BeginParse(CellSliceContext? context = null) => new(this, context);

    /// <summary>
    /// Initializes a new instance of the <see cref="CellSlice"/> from specified payload and cell references.
    /// </summary>
    /// <param name="payload">The payload.</param>
    /// <param name="refs">The references.</param>
    /// <param name="bitsCount">The size of the payload in bits.</param>
    /// <param name="context">The deserializing TLB schema context.</param>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public static CellSlice BeginParse(
        ReadOnlySpan<byte> payload,
        ReadOnlySpan<Cell> refs = default,
        int? bitsCount = null,
        CellSliceContext? context = null
    )
    {
        ValidatePayload(payload.Length, nameof(payload));
        ValidateRefs(refs.Length, nameof(refs));

        int validBitsCount = ValidateBitsCount(payload.Length, bitsCount);

        return new(payload, refs, validBitsCount, context);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CellBuilder"/> class for creating a new cell.
    /// </summary>
    /// <returns>The initialized object <see cref="CellBuilder"/>.</returns>
    public static CellBuilder BeginCell() => new();

    /// <inheritdoc cref="BeginCell()"/>
    /// <param name="payload">The payload buffer of a cell.</param>
    /// <param name="refs">The references buffer of a cell. If not specified, an empty array will be used.</param>
    /// <param name="bitsCount">
    /// The number of bits of the <paramref name="payload"/>.
    /// If not specified, it will be calculated from the size of the <paramref name="payload"/>.
    /// </param>
    /// <inheritdoc cref="ValidateBitsCount"/>
    public static CellBuilder BeginCell(Span<byte> payload, Span<Cell> refs = default, int? bitsCount = null)
    {
        if (payload.Length > PayloadSizeNeeded)
            throw new ArgumentException($"The number of bytes is greater than {PayloadSizeNeeded}.", nameof(payload));

        ValidatePayload(payload.Length, nameof(payload));
        ValidateRefs(refs.Length, nameof(refs));
        int validBitsCount = ValidateBitsCount(payload.Length, bitsCount);

        return new CellBuilder(payload, validBitsCount, refs);
    }

    /// <summary>
    /// Gets the first <see cref="BoC.RootCells">root cell</see> from the <see cref="BoC"/>.
    /// </summary>
    /// <param name="boc">The <see cref="BoC"/>.</param>
    /// <returns>The first root cell from the <see cref="BoC"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public static Cell FromBoC(BoC boc) => boc.RootCells[0];

    /// <summary>
    /// Deserializes <see cref="BoC"/> from a byte array and take the first <see cref="BoC.RootCells">root cell</see>.
    /// </summary>
    /// <param name="bytes">The byte array.</param>
    /// <returns>The first root cell from the deserialized <see cref="BoC"/>.</returns>
    /// <inheritdoc cref="BoC(ReadOnlyMemory{byte})" path="/exception"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public static Cell FromBoC(ReadOnlySpan<byte> bytes) => new BoC(bytes).RootCells[0];

    /// <inheritdoc cref="FromBoC(ReadOnlySpan{byte})"/>
    public static Cell FromBoC(ReadOnlyMemory<byte> bytes) => new BoC(bytes).RootCells[0];

    /// <summary>
    /// Deserializes <see cref="BoC"/> from a HEX string and take the first <see cref="BoC.RootCells">root cell</see>.
    /// </summary>
    /// <param name="hex">A HEX string.</param>
    /// <returns>The first root cell from the deserialized <see cref="BoC"/>.</returns>
    /// <inheritdoc cref="BoC.FromHex(string)" path="/exception"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public static Cell FromHex(string hex) => BoC.FromHex(hex).RootCells[0];

    /// <summary>
    /// Deserializes <see cref="BoC"/> from a Base64 string and the take first <see cref="BoC.RootCells">root cell</see>.
    /// </summary>
    /// <param name="base64">A Base64 string.</param>
    /// <returns>The first root cell from the deserialized <see cref="BoC"/>.</returns>
    /// <inheritdoc cref="BoC.FromBase64(string)" path="/exception"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public static Cell FromBase64(string base64) => BoC.FromBase64(base64).RootCells[0];

    /// <summary>
    /// Serializes specified schema to a <see cref="Cell"/>.
    /// </summary>
    /// <param name="schema">The TL-B schema.</param>
    /// <returns>The cell that contains a serialized schema.</returns>
    public static Cell FromSchema(ITLBSchema schema)
    {
        CellBuilder builder = BeginCell();
        builder.StoreSchema(schema);

        return builder.EndCell();
    }

    /// <summary>
    /// Dumps cell and refs into a string, like explorers do.
    /// </summary>
    public string Dump()
    {
        StringBuilder sb = new();
        InternalDump(sb, 0);

        return sb.ToString(0, sb.Length - 1);
    }

    /// <summary>
    /// Checks if this cell is <see cref="Empty">empty</see>.
    /// </summary>
    /// <returns><see cref="bool">true</see> if this cell is empty; otherwise, <see cref="bool">false</see>.</returns>
    public bool IsEmpty() => BitsCount == 0 && Refs.Count == 0;

    /// <summary>
    /// Dumps cell and refs into a string, like explorers do.
    /// </summary>
    /// <param name="sb">The root string builder.</param>
    /// <param name="deep">Current depth from root cell.</param>
    private void InternalDump(StringBuilder sb, int deep)
    {
        if (sb.Length > 524288)
            return;

        if (deep > 0)
            sb.Append(new string(' ', deep * 4));

        string t = Type switch
        {
            CellType.MerkleProof => "mp",
            CellType.MerkleUpdate => "mu",
            CellType.Pruned => "p",
            CellType.Library => "l",
            _ => "x"
        };
        string hex = Convert.ToHexString(Payload.Span);

        sb.Append(t);
        sb.Append('[');
        sb.Append(BitsCount);
        sb.Append(']');
        sb.Append('{');

        if (IsAugmented && BitsCount % BitsHelper.BitsInByte <= 4)
        {
            sb.Append(hex, 0, hex.Length - 1);
            sb.Append('_');
        }
        else
        {
            sb.Append(hex);
        }

        sb.AppendLine("}");

        if (Refs.Count > 0)
        {
            deep++;

            foreach (Cell cell in Refs.Span)
                cell.InternalDump(sb, deep);
        }
    }
    public override int GetHashCode() => _hashCode;
    public override bool Equals(object? obj) => Equals(obj as Cell);
    public bool Equals(Cell? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (
            Type == other.Type &&
            HasHashes == other.HasHashes &&
            LevelMask.Mask == other.LevelMask.Mask &&
            BitsCount == other.BitsCount &&
            Refs.Count == other.Refs.Count
        )
        {
            if (!_hashes.Calculated)
                CalculateHashes();

            if (!other._hashes.Calculated)
                other.CalculateHashes();

            return _hashes.GetHashCode() == other._hashes.GetHashCode() && _hashes.Equals(other._hashes);
        }

        return false;
    }
    public string ToString(BytesEncoding encoding) => ToBoC().ToString(encoding);
    private void CalculateHashes()
    {
        Span<byte> buffer = stackalloc byte[MaxBufferSize];

        CalculateHashes(buffer);
    }
    private void CalculateHashes(Span<byte> buffer)
    {
        if (_hashes.Calculated)
            return;

        int totalHashCount = LevelMask.HashesCount;
        int hashIndexOffset = Type == CellType.Pruned ? totalHashCount - 1 : 0;
        ReadOnlySpan<Cell> refs = Refs.Span;
        int refsCount = refs.Length;
        int levelCount = LevelMask.Level + 1;
        bool isMerkle = Type is CellType.MerkleProof or CellType.MerkleUpdate;
        byte[] hashesBuffer = new byte[Hash.BytesSize * totalHashCount];
        InlineArray3<Hash> hashes = new();
        InlineArray3<short> depths = new();

        for (int ri = 0; ri < refsCount; ri++)
            refs[ri].CalculateHashes(buffer);

        for (int li = 0, written = 0; li <= levelCount; li++)
        {
            if (!LevelMask.IsSignificant(li) || li < hashIndexOffset)
                continue;

            BoCWriter writer = new(buffer);
            SerializeDescriptors(ref writer, LevelMask.Apply(li).Mask);

            if (written == 0)
            {
                if (li != 0 && Type != CellType.Pruned)
                    throw new Exception("not pruned or 0.");

                writer.Write(Payload.Span);
            }
            else
            {
                if (li == 0 || Type == CellType.Pruned)
                    throw new Exception("not pruned or 0.");

                writer.Write(hashes[written - 1].AsSpan());
            }

            short depth = 0;

            if (refsCount > 0)
            {
                LevelMask nextMask = isMerkle ? li + 1 : li;

                for (int ri = 0; ri < refsCount; ri++)
                {
                    short refDepth = refs[ri].GetDepth(nextMask);

                    writer.Write(refDepth);

                    if (refDepth > depth)
                        depth = refDepth;
                }

                if (++depth >= MaxDepth)
                    throw new Exception("Depth is more than max depth.");

                for (int ri = 0; ri < refsCount; ri++)
                    writer.Write(refs[ri].GetHash(nextMask).AsSpan());
            }

            Span<byte> bytes = writer.Data[..writer.Position];
            Memory<byte> hashBuffer = hashesBuffer.AsMemory(written * Hash.BytesSize, Hash.BytesSize);

            SHA256.HashData(bytes, hashBuffer.Span);

            depths[written] = depth;
            hashes[written] = new Hash(hashBuffer);
            written++;
        }

        _hashes = new(hashes, depths, totalHashCount);
    }
    internal bool ValidateHashes()
    {
        CellHashes hashes = _hashes;
        _hashes = default;

        if (HasHashes && !hashes.Calculated)
            throw new Exception($"Cell doesn't have hashes with enabled flag '{nameof(HasHashes)}'.");

        CalculateHashes();

        return hashes.GetHashCode() == _hashes.GetHashCode() && hashes.Equals(_hashes);
    }

    /// <summary>
    /// Serializes the cell descriptors to the <see cref="BoCWriter"/>.
    /// </summary>
    /// <param name="writer">The BoC writer.</param>
    /// <param name="levelMask">The necessary level mask.</param>
    /// <param name="withHashes">Add <see cref="HasHashes"/> flag to descriptors.</param>
    private void SerializeDescriptors(ref BoCWriter writer, int levelMask, bool withHashes = false)
    {
        byte firstByte = (byte)(
            Refs.Count +
            (IsExotic ? 0x08 : 0x00) +
            (levelMask << 5) +
            (withHashes ? 0x10 : 0x00)
        );
        byte secondByte = (byte)((BitsCount >> 3 << 1) + (IsAugmented ? 1 : 0));

        writer.Write(firstByte);
        writer.Write(secondByte);

        if (withHashes)
            SerializeHashes(ref writer);
    }

    /// <summary>
    /// Serializes the cell hashes and depths to the <see cref="BoCWriter"/>.
    /// </summary>
    /// <param name="writer">The BoC writer.</param>
    private void SerializeHashes(ref BoCWriter writer)
    {
        if (!_hashes.Calculated)
            CalculateHashes();

        if (LevelMask.HashesCount != _hashes.Count)
        {
            throw new BoCException(
                $"The number of calculated hashes ({_hashes.Count}) " +
                $"is not equals hashes count ({LevelMask.HashesCount}) of level mask.",
                ref writer
            );
        }

        _hashes.Serialize(ref writer);
    }

    /// <summary>
    /// Serializes reference's indexes of the cell to the <see cref="BoCWriter"/>.
    /// </summary>
    /// <param name="writer">The BoC writer.</param>
    /// <param name="cellNumSizeBytes">The number of bytes needed to store the number of cells. It's a <see cref="BoC.CellNumSizeBytes">BoC parameter</see>.</param>
    private void SerializeRefs(ref BoCWriter writer, int cellNumSizeBytes)
    {
        ReadOnlySpan<Cell> cellRefs = Refs.Span;

        for (int i = 0, count = cellRefs.Length; i < count; i++)
            writer.Write(cellRefs[i].Index, cellNumSizeBytes);
    }

    /// <summary>
    /// Computes the hash code of this cell.
    /// </summary>
    /// <returns>The hash code</returns>
    private int ComputeHashCode() => HashCode.Combine(BitsCount, Refs.Count);

    /// <summary>
    /// Validates cell's payload length.
    /// </summary>
    /// <param name="payloadLength">The number of the cell's payload bytes.</param>
    /// <param name="paramName">The name of the parameter.</param>
    /// <exception cref="ArgumentException"/>
    private static void ValidatePayload(int payloadLength, string paramName)
    {
        if (payloadLength > PayloadSizeNeeded)
            throw new ArgumentException($"The number of bytes is greater than {PayloadSizeNeeded}.", paramName);
    }

    /// <summary>
    /// Validates cell's references length.
    /// </summary>
    /// <param name="refsLength">The number of the cell's references.</param>
    /// <param name="paramName">The name of the parameter.</param>
    /// <exception cref="ArgumentException"/>
    private static void ValidateRefs(int refsLength, string paramName)
    {
        if (refsLength > MaxRefs)
            throw new ArgumentException($"The number of references is greater than {MaxRefs}.", paramName);
    }

    /// <summary>
    /// Validates cell's bits count.
    /// </summary>
    /// <param name="payloadLength">The length of the cell's payload.</param>
    /// <param name="bitsCount">
    /// The number of bits of the payload.
    /// If not specified, it will be calculated from the size of the <paramref name="payloadLength"/>.
    /// </param>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    private static int ValidateBitsCount(int payloadLength, int? bitsCount)
    {
        int dataLengthBits = payloadLength * BitsHelper.BitsInByte;

        if (!bitsCount.HasValue)
            return dataLengthBits > MaxBitsCount ? MaxBitsCount : dataLengthBits;

        int value = bitsCount.Value;

        if (value is < 0 or > MaxBitsCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bitsCount),
                value,
                $"The number of bits must be between 0 and {MaxBitsCount}."
            );
        }

        if (value > dataLengthBits)
        {
            throw new ArgumentException(
         "The number of bits is greater than the number of bits of the payload.",
                nameof(bitsCount)
            );
        }

        return value;
    }
}