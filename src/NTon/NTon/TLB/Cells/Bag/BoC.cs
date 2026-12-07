using System.Buffers;
using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Text;
using Force.Crc32;
using NTon.TL;
using NTon.TLB.Cells.Exotic;
using NTon.Utils;

namespace NTon.TLB.Cells.Bag;

/// <summary>
/// Bag of Cells (BoC) is a format for serializing cells into byte arrays.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/serialization/boc"/>
[BytesJsonConverter<BoC>]
[TLSchema("serialized_boc#b5ee9c72 " +
    "has_idx:(## 1) " +
    "has_crc32c:(## 1) " +
    "has_cache_bits:(## 1) " +
    "flags:(## 2) { flags = 0 } " +
    "size:(## 3) { size <= 4 } " +
    "off_bytes:(## 8) { off_bytes <= 8 } " +
    "cells:(##(size * 8)) " +
    "roots:(##(size * 8)) { roots >= 1 } " +
    "absent:(##(size * 8)) { roots + absent <= cells } " +
    "tot_cells_size:(##(off_bytes * 8)) " +
    "root_list:(roots * ##(size * 8)) " +
    "index:has_idx?(cells * ##(off_bytes * 8)) " +
    "cell_data:(tot_cells_size * [ uint8 ]) " +
    "crc32c:has_crc32c?uint32 " +
    "= BagOfCells"
)]
public class BoC : IBytesConvertible<BoC>, IEquatable<BoC>
{
    public const int DefaultMaxRoots = 16384;
    public static uint OpCode => 0x729CEEB5; // reversed 0xB5EE9C72

    /// <summary>
    /// <para>It has cells index.</para>
    /// <para>has_idx:(## 1)</para>
    /// </summary>
    public bool HasIndex { get; }

    /// <summary>
    /// <para>It has Crc32C checksum.</para>
    /// <para>has_crc32c:(## 1)</para>
    /// </summary>
    public bool HasCrc32C { get; }

    /// <summary>
    /// has_cache_bits:(## 1)
    /// </summary>
    /// <exception cref="ArgumentException"/>
    public bool HasCacheBits
    {
        get;
        private init
        {
            if (value && !HasIndex)
                throw new ArgumentException($"Flag can't be set without {HasIndex} flag.", nameof(HasCacheBits));

            field = value;
        }
    }

    /// <summary>
    /// <para>flags:(## 2) { flags = 0 }</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public int Flags
    {
        get;
        private init
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(value, 0, nameof(Flags));

            field = value;
        }
    }

    /// <summary>
    /// <para>The number of bytes needed to store the number of cells.</para>
    /// <para>size: (## 3) { size &lt;= 4 }</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public int CellNumSizeBytes
    {
        get;
        private init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 4, nameof(CellNumSizeBytes));

            field = value;
        }
    }

    /// <summary>
    /// <para>Number of bytes to store the size of the serialized cells.</para>
    /// <para>off_bytes:(## 8) { off_bytes &lt;= 8 }</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public int DataSizeBytes
    {
        get;
        private init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 8, nameof(DataSizeBytes));

            field = value;
        }
    }

    /// <summary>
    /// <para>Number of cells.</para>
    /// <para>cells:(##(size * 8))</para>
    /// </summary>
    public int NumberOfCells { get; }

    /// <summary>
    /// <para>Number of root cells.</para>
    /// <para>roots:(##(size * 8)) { roots >= 1 }</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public int NumberOfRootCells
    {
        get;
        private init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(NumberOfRootCells));

            field = value;
        }
    }

    /// <summary>
    /// <para>Absent, always 0 (in current implementations).</para>
    /// <para>absent:(##(size * 8)) { roots + absent &lt;= cells }</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public int Absent
    {
        get;
        private init
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(value, 0, nameof(Absent));

            field = value;
        }
    }

    /// <summary>
    /// <para>Size of serialized cells.</para>
    /// <para>tot_cells_size:(##(off_bytes * 8))</para>
    /// </summary>
    public int DataLength { get; }

    /// <summary>
    /// <para>The list of the root <see cref="Cell">cells</see>.</para>
    /// <para>root_list:(roots * ##(size * 8))</para>
    /// </summary>
    public IReadOnlyList<Cell> RootCells { get; }

    /// <summary>
    /// The all cells of this BoC.
    /// </summary>
    private readonly IList<Cell> _sortedCells;

    /// <summary>
    /// <para>The cells index.</para>
    /// <para>index:has_idx?(cells * ##(off_bytes * 8))</para>
    /// </summary>
    private readonly int[] _cellsIndex;

    /// <inheritdoc cref="BoC(ReadOnlyMemory{byte})"/>
    public BoC(ReadOnlySpan<byte> data) : this(new ReadOnlyMemory<byte>([.. data])) { }

    /// <summary>
    /// Deserializes <see cref="BoC"/> from a byte array.
    /// </summary>
    /// <param name="data">The byte array.</param>
    /// <exception cref="BoCException"/>
    public BoC(ReadOnlyMemory<byte> data)
    {
        BoCReader reader = new(data);

        if (reader.AvailableLength < 11)
            throw new BoCException("At least 11 bytes of data are required.", ref reader);

        uint opCode = reader.ReadOpCode();

        if (opCode != OpCode)
        {
            throw new BoCException(
                $"Invalid prefix: 0x{OpCode.ToHex()} expected, actual 0x{opCode.ToHex()}.",
                ref reader
            );
        }

        byte flagAndSize = reader.ReadByte();

        HasIndex = (flagAndSize & 128) > 0; // has_idx:(## 1)
        HasCrc32C = (flagAndSize & 64) > 0; // has_crc32c:(## 1)
        HasCacheBits = (flagAndSize & 32) > 0; // has_cache_bits:(## 1)
        Flags = flagAndSize & 0b00011000; // flags:(## 2) { flags = 0 }
        CellNumSizeBytes = flagAndSize & 0b00000111; // size:(## 3) { size <= 4 }
        DataSizeBytes = reader.ReadByte(); // off_bytes:(## 8) { off_bytes <= 8 }
        NumberOfCells = reader.ReadInt32(CellNumSizeBytes); // cells:(##(size * 8))
        NumberOfRootCells = reader.ReadInt32(CellNumSizeBytes); // roots:(##(size * 8)) { roots >= 1 }
        Absent = reader.ReadInt32(CellNumSizeBytes); // absent:(##(size * 8)) { roots + absent <= cells }
        DataLength = reader.ReadInt32(DataSizeBytes); // tot_cells_size:(##(off_bytes * 8))

        // crc32c:has_crc32c?uint32
        if (HasCrc32C)
        {
            uint expectedCrc = BinaryPrimitives.ReadUInt32LittleEndian(reader.Data[^4..]);
            uint actualCrc = Crc32CAlgorithm.Compute(reader.Data[..^4]);

            if (expectedCrc != actualCrc)
            {
                throw new BoCException(
                    $"CRC32C hash 0x{actualCrc.ToHex()} does not match expected hash 0x{expectedCrc.ToHex()}.",
                    ref reader
                );
            }
        }

        // root_list:(roots * ##(size * 8))
        Span<int> rootList = NumberOfRootCells <= 1024
            ? stackalloc int[NumberOfRootCells]
            : new int[NumberOfRootCells];

        for (int i = 0; i < rootList.Length; i++)
            rootList[i] = reader.ReadInt32(CellNumSizeBytes);

        _sortedCells = new Cell[NumberOfCells];
        _cellsIndex = new int[NumberOfCells + 1];

        // index:has_idx?(cells * ##(off_bytes * 8))
        if (HasIndex)
        {
            for (int i = 1, count = NumberOfCells; i <= count; i++)
                _cellsIndex[i] = reader.ReadInt32(DataSizeBytes) / 2;
        }

        BoCReader cellsReader = reader.Slice();

        if (!HasIndex)
        {
            for (int i = 1, count = NumberOfCells; i <= count; i++)
                _cellsIndex[i] = CellMetaData.SkipCell(ref cellsReader, CellNumSizeBytes);
        }

        RootCells = ParseRootCells(ref cellsReader, rootList); // cell_data:(tot_cells_size * [ uint8 ])
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BoC"/> class from a single root <see cref="Cell"/>.
    /// </summary>
    /// <param name="cell">The root <see cref="Cell"/>.</param>
    /// <param name="flags">The parameters for creating a <see cref="BoC"/>.</param>
    public BoC(Cell cell, BoCParams flags = default) : this([cell], flags) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="BoC"/> class from few root <see cref="Cell">cells</see>.
    /// </summary>
    /// <param name="cells">The root <see cref="Cell">cells</see>.</param>
    /// <param name="flags">The parameters for creating a <see cref="BoC"/>.</param>
    public BoC(Cell[] cells, BoCParams flags = default)
    {
        HasIndex = flags.WithIndex;
        HasCrc32C = flags.WithCrc;
        HasCacheBits = flags.WithCache;
        NumberOfRootCells = cells.Length;
        RootCells = cells.AsReadOnly();

        FlattenIndex flattenIndex = new(cells);
        flattenIndex.Sort();

        List<Cell> sortedCells = flattenIndex.SortedCells;
        int numberOfCells = sortedCells.Count;
        int payloadSize = 0;

        NumberOfCells = numberOfCells;
        CellNumSizeBytes = numberOfCells.GetBytesCount();
        _sortedCells = sortedCells;
        _cellsIndex = HasIndex ? new int[numberOfCells] : [];

        for (int i = 0; i < numberOfCells; i++)
            payloadSize += sortedCells[i].GetSerializedSize(CellNumSizeBytes);

        DataSizeBytes = payloadSize.GetBytesCount();
        DataLength = payloadSize;
    }

    /// <summary>
    /// Calculates the number of bytes that are needed to serialize this <see cref="BoC"/>.
    /// </summary>
    /// <returns>The number of bytes.</returns>
    public int GetPayloadSize()
    {
        return
            + 6 // serialized_boc#b5ee9c72 + has_idx .. off_bytes
            + CellNumSizeBytes * (3 + NumberOfRootCells) // cells + roots + absent + root_list
            + DataSizeBytes // tot_cells_size
            + (HasIndex ? NumberOfCells * DataSizeBytes : 0) // index
            + (HasCrc32C ? 4 : 0) // crc32c
            + DataLength; // tot_cells_size
    }

    /// <summary>
    /// Serializes this <see cref="BoC"/> to bytes.
    /// </summary>
    /// <param name="destination">The buffer to receive the serialized <see cref="BoC"/>.</param>
    /// <returns>The total number of bytes written to <paramref name="destination"/>.</returns>
    public int ToBytes(Span<byte> destination)
    {
        BoCWriter writer = new(destination);

        byte flagsByte = 0;

        if (HasIndex)
            flagsByte |= 0b1_0_0_00_000; // has_idx:(## 1)

        if (HasCrc32C)
            flagsByte |= 0b0_1_0_00_000; // has_crc32c:(## 1)

        if (HasCacheBits)
            flagsByte |= 0b0_0_1_00_000; // has_cache_bits:(## 1)

        // flagsByte |= Flags; flags:(## 2) { flags = 0 }
        flagsByte |= (byte)CellNumSizeBytes; // size:(## 3) { size <= 4 }

        writer.Write(OpCode); // serialized_boc#b5ee9c72
        writer.Write(flagsByte); // has_idx .. size
        writer.Write((byte)DataSizeBytes); // off_bytes:(## 8) { off_bytes <= 8 }
        writer.Write(NumberOfCells, CellNumSizeBytes); // cells:(##(size * 8))
        writer.Write(NumberOfRootCells, CellNumSizeBytes); // roots:(##(size * 8)) { roots >= 1 }
        writer.Write(0, CellNumSizeBytes); // absent:(##(size * 8)) { roots + absent <= cells }
        writer.Write(DataLength, DataSizeBytes); // tot_cells_size:(##(off_bytes * 8))

        // root_list:(roots * ##(size * 8))
        for (int i = 0, count = RootCells.Count; i < count; i++)
            writer.Write(RootCells[i].Index, CellNumSizeBytes);

        // index:has_idx?(cells * ##(off_bytes * 8))
        if (HasIndex)
        {
            for (int i = 0, count = _cellsIndex.Length; i < count; i++)
                writer.Write(_cellsIndex[i], DataSizeBytes);
        }

        // cell_data:(tot_cells_size * [ uint8 ])
        for (int i = 0, count = _sortedCells.Count; i < count; i++)
            _sortedCells[i].Serialize(ref writer, CellNumSizeBytes);

        // crc32c:has_crc32c?uint32
        if (HasCrc32C)
        {
            uint crc = Crc32CAlgorithm.Compute(writer.Data[..^4]);
            writer.Write(crc);
        }

        return writer.Position;
    }

    /// <summary>
    /// Serializes this <see cref="BoC"/> to bytes.
    /// </summary>
    /// <returns>The buffer that contains the serialized <see cref="BoC"/>.</returns>
    /// <exception cref="BoCException"/>
    public byte[] ToBytes()
    {
        byte[] buffer = new byte[GetPayloadSize()];

        ToBytes(buffer);

        return buffer;
    }

    /// <summary>
    /// Deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from this BagOfCell.
    /// </summary>
    /// <param name="context">The deserializing TLB schema context.</param>
    /// <inheritdoc cref="Cell.Load{T}(CellSliceContext?)"/>
    public T Load<T>(CellSliceContext? context = null)
        where T : IDeserializableTLBSchema<T>
        => RootCells[0].Load<T>(context ?? new CellSliceContext());

    /// <summary>
    /// <para>Dumps all <see cref="RootCells"/> into a string, like explorers do.</para>
    /// <para>See more at <see cref="Cell.Dump()"/>.</para>
    /// </summary>
    public string DumpCells()
    {
        StringBuilder sb = new();

        foreach (Cell cell in RootCells)
            sb.Append(cell.Dump());

        return sb.ToString();
    }

    /// <inheritdoc cref="IBytesConvertible{T}.FromHex(string)"/>
    /// <inheritdoc cref="BoC(ReadOnlyMemory{byte})"/>
    public static BoC FromHex(string s) => new(Convert.FromHexString(s));

    /// <inheritdoc cref="IBytesConvertible{T}.FromBase64(string)"/>
    /// <inheritdoc cref="BoC(ReadOnlyMemory{byte})"/>
    public static BoC FromBase64(string s) => new(Convert.FromBase64String(s));

    /// <exception cref="BoCException"/>
    private ReadOnlyCollection<Cell> ParseRootCells(ref BoCReader reader, scoped Span<int> rootList)
    {
        Cell[] rootCells = new Cell[rootList.Length];

        for (int i = NumberOfCells - 1; i >= 0; i--)
        {
            reader.Position = _cellsIndex[i]; // start position

            CellMetaData cellInfo = new(ref reader, _sortedCells, i, CellNumSizeBytes);
            Cell cell = _sortedCells[i] = cellInfo.Type switch
            {
                CellType.Ordinary => new Cell(cellInfo),
                CellType.Pruned => new PrunedCell(cellInfo),
                CellType.Library => new LibraryCell(cellInfo),
                CellType.MerkleProof => new MerkleProofCell(cellInfo),
                CellType.MerkleUpdate => new MerkleUpdateCell(cellInfo),
                _ => throw new BoCException($"Unknown type '{cellInfo.Type}' of a cell.", ref reader),
            };

            if (reader.Position != _cellsIndex[i + 1]) // end position
                throw new BoCException("Out of range the cell slice.", ref reader);

            if (cell.HasHashes && !cell.ValidateHashes())
                throw new BoCException("Mismatch cell hashes.", ref reader);
        }

        for (int i = 0; i < rootList.Length; i++)
            rootCells[i] = _sortedCells[rootList[i]];

        return rootCells.AsReadOnly();
    }
    public override int GetHashCode()
        => HashCode.Combine(HasIndex, HasCrc32C, HasCacheBits, NumberOfCells, NumberOfRootCells, DataLength);
    public override bool Equals(object? obj) => Equals(obj as BoC);
    public bool Equals(BoC? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return
            other.HasIndex == HasIndex &&
            other.HasCrc32C == HasCrc32C &&
            other.HasCacheBits == HasCacheBits &&
            other.Flags == Flags &&
            other.CellNumSizeBytes == CellNumSizeBytes &&
            other.DataSizeBytes == DataSizeBytes &&
            other.Absent == Absent &&
            DataEquals(other);
    }
    public bool DataEquals(BoC other)
    {
        return
            other.NumberOfCells == NumberOfCells &&
            other.NumberOfRootCells == NumberOfRootCells &&
            other.DataLength == DataLength &&
            other.RootCells.SequenceEqual(RootCells);
    }

    /// <inheritdoc cref="IBytesConvertible{T}.ToString(BytesEncoding)"/>
    /// <inheritdoc cref="ToBytes()" path="/exception"/>
    public string ToString(BytesEncoding encoding)
    {
        int size = GetPayloadSize();
        byte[] buffer = ArrayPool<byte>.Shared.Rent(size);
        Span<byte> bufferSegment = new(buffer, 0, size);

        try
        {
            ToBytes(bufferSegment);

            return BytesConvertibleCore.EncodeBytes(bufferSegment, encoding);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}