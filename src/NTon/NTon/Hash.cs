using System.Buffers.Binary;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using NTon.TL;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;
using NativeInt256 = MissingValues.Int256;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon;

/// <summary>
/// Represents a 256-bit number or array of 32 bytes.
/// </summary>
[BytesJsonConverter<Hash>]
[TLSchema("int256 8*[ int ] = Int256")]
public record Hash :
    IBytesConvertible<Hash>,
    IComparable<Hash>,
    IComparisonOperators<Hash, Hash, bool>,
    IDeserializableTLBSchema<Hash>,
    IDeserializableTLSchema
{
    /// <summary>
    /// The number of bytes in a hash.
    /// </summary>
    public const int BytesSize = BitsHelper.BytesInInt256;

    /// <summary>
    /// The number of bits in a hash.
    /// </summary>
    public const int BitsSize = BitsHelper.BitsInInt256;

    /// <summary>
    /// Represents an instance of the <see cref="Hash"/> class with zero bytes.
    /// </summary>
    public static Hash Zero { get; }

    /// <summary>
    /// Represents an instance of the <see cref="Hash"/> class with 0xFF bytes.
    /// </summary>
    public static Hash MaxValue { get; }

    /// <summary>
    /// The bytes of this object.
    /// </summary>
    public ReadOnlyMemory<byte> Bytes
    {
        get;
        private init
        {
            if (value.Length != BytesSize)
            {
                throw new ArgumentException(
                    $"Must have {BytesSize} bytes. Was {value.Length} bytes.",
                    nameof(Bytes)
                );
            }

            field = value;
            _hashCode = BinaryPrimitives.ReadInt32LittleEndian(value.Span);
        }
    }
    public static TLSchemaAttribute MetaData { get; } = typeof(Hash).GetCustomAttribute<TLSchemaAttribute>()
        ?? throw new Exception($"Class '{nameof(Hash)}' don't have attribute '{nameof(TLSchemaAttribute)}'.");
    public static uint OpCode => MetaData.OpCode;
    public string Type => MetaData.Type;

    private readonly int _hashCode;
    static Hash()
    {
        Zero = new(new byte[BytesSize], false);

        byte[] maxValue = new byte[BytesSize];
        maxValue.AsSpan().Fill(0xFF);
        MaxValue = new(maxValue, false);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Hash"/> class from a byte array.
    /// </summary>
    /// <param name="bytes">The byte array.</param>
    /// <exception cref="ArgumentException"/>
    public Hash(ReadOnlySpan<byte> bytes) => Bytes = bytes.ToArray();

    /// <param name="copy">If <see cref="bool">true</see>, the original <paramref name="bytes"/> will be copied to <see cref="Bytes"/>; otherwise it will be used.</param>
    /// <inheritdoc cref="Hash(ReadOnlySpan{byte})"/>
    public Hash(ReadOnlyMemory<byte> bytes, bool copy = false) => Bytes = copy ? bytes.ToArray() : bytes;

    /// <summary>
    /// Initializes a new instance of the <see cref="Hash"/> class from data from the <see cref="TLReader"/>.
    /// </summary>
    /// <param name="reader">The TL reader.</param>
    /// <inheritdoc cref="TLReader.ReadBytes(int)" path="/exception"/>
    public Hash(ref TLReader reader) => Bytes = reader.ReadBytes(BytesSize).ToArray();

    /// <summary>
    /// Initializes a new instance of the <see cref="Hash"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadBytes(int)" path="/exception"/>
    public Hash(ref CellSlice slice) => Bytes = slice.LoadBytes(BytesSize).ToArray();

    /// <summary>
    /// Initializes a new instance of the <see cref="Hash"/> class from a <see cref="NativeInt256"/> value.
    /// </summary>
    /// <param name="value">The <see cref="NativeInt256"/> value.</param>
    public Hash(NativeInt256 value)
    {
        byte[] bytes = new byte[BytesSize];
        ((IBinaryInteger<NativeInt256>)value).WriteBigEndian(bytes);

        Bytes = bytes;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Hash"/> class from a <see cref="NativeUInt256"/> value.
    /// </summary>
    /// <param name="value">The <see cref="NativeUInt256"/> value.</param>
    public Hash(NativeUInt256 value)
    {
        byte[] bytes = new byte[BytesSize];
        ((IBinaryInteger<NativeUInt256>)value).WriteBigEndian(bytes);

        Bytes = bytes;
    }
    public static Hash FromHex(string s) => new(Convert.FromHexString(s), false);
    public static Hash FromBase64(string s) => new(Convert.FromBase64String(s), false);

    /// <returns>The hash of the data is represented as a <see cref="Hash"/> object.</returns>
    /// <inheritdoc cref="SHA256.HashData(ReadOnlySpan{byte})"/>
    public static Hash FromSha256Hash(ReadOnlySpan<byte> source) => new(SHA256.HashData(source), false);
    public int GetPayloadSize() => BitsSize;
    public void Serialize(ref CellBuilder builder) => builder.StoreBytes(Bytes.Span);
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    void ITLSchema.GetHash(Span<byte> destination) => throw new NotSupportedException(nameof(Hash));
    Hash ITLSchema.GetHash() => throw new NotSupportedException(nameof(Hash));
    public static Hash Deserialize(ref CellSlice slice) => new(ref slice);
    public int GetPayloadSize(bool withOpCode) => BytesSize;
    public void Serialize(ref TLWriter writer, bool withOpCode) => writer.Write(Bytes.Span);
    public byte[] ToBytes(bool withOpCode) => TLSchemaExtensions.ToBytes(this, withOpCode);
    public int ToBytes(Span<byte> destination, bool withOpCode)
        => TLSchemaExtensions.ToBytes(this, destination, withOpCode);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new Hash(ref reader);

    /// <summary>
    /// Creates a random hash.
    /// </summary>
    /// <returns>A random hash.</returns>
    public static Hash CreateRandom()
    {
        byte[] bytes = new byte[BytesSize];
        RandomNumberGenerator.Fill(bytes);

        return new(bytes, false);
    }

    /// <inheritdoc cref="ReadOnlyMemory{T}.Span"/>
    public ReadOnlySpan<byte> AsSpan() => Bytes.Span;

    /// <summary>
    /// Converts the hash to <see cref="NativeInt256"/>.
    /// </summary>
    /// <param name="isBigEndian">Converts to big-endian format or not.</param>
    /// <returns>The converted hash.</returns>
    public NativeInt256 ToInt256(bool isBigEndian = true) => ReadNumber256<NativeInt256>(false, isBigEndian);

    /// <summary>
    /// Converts the hash to <see cref="NativeUInt256"/>.
    /// </summary>
    /// <param name="isBigEndian">Converts to big-endian format or not.</param>
    /// <returns>The converted hash.</returns>
    public NativeUInt256 ToUInt256(bool isBigEndian = true) => ReadNumber256<NativeUInt256>(false, isBigEndian);
    public int CompareTo(Hash? other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return Bytes.Span.SequenceCompareTo(other.Bytes.Span);
    }
    public virtual bool Equals(Hash? other)
        => other is not null && (ReferenceEquals(this, other) || Bytes.Span.SequenceEqual(other.Bytes.Span));
    public override int GetHashCode() => _hashCode;
    public override string ToString() => ToString(BytesEncoding.Hex);
    public string ToString(BytesEncoding encoding) => BytesConvertibleCore.EncodeBytes(AsSpan(), encoding);
    private T ReadNumber256<T>(bool isUnsigned, bool isBigEndian = true)
        where T : IBinaryInteger<T>
    {
        return isBigEndian
            ? IntegerExtension<T>.ReadBigEndian(AsSpan(), isUnsigned)
            : IntegerExtension<T>.ReadLittleEndian(AsSpan(), isUnsigned);
    }
    public static Hash operator ^(Hash left, Hash right)
    {
        ReadOnlySpan<byte> la = left.AsSpan();
        ReadOnlySpan<byte> ra = right.AsSpan();
        byte[] result = new byte[BytesSize];
        Span<byte> res = result.AsSpan();

        if (Avx2.IsSupported)
        {
            Vector256<ulong> v1 = MemoryMarshal.Read<Vector256<ulong>>(la);
            Vector256<ulong> v2 = MemoryMarshal.Read<Vector256<ulong>>(ra);
            Vector256<ulong> vx = Avx2.Xor(v1, v2);

            MemoryMarshal.Write(res, in vx);
        }
        else if (Vector256.IsHardwareAccelerated)
        {
            Vector256<ulong> v1 = MemoryMarshal.Read<Vector256<ulong>>(la);
            Vector256<ulong> v2 = MemoryMarshal.Read<Vector256<ulong>>(ra);
            Vector256<ulong> vx = v1 ^ v2;

            MemoryMarshal.Write(res, in vx);
        }
        else
        {
            for (int i = 0; i < BytesSize; i++)
                res[i] = (byte)(la[i] ^ ra[i]);
        }

        return new Hash(result, false);
    }
    public static bool operator >(Hash left, Hash right) => left.CompareTo(right) > 0;
    public static bool operator >=(Hash left, Hash right) => left.CompareTo(right) >= 0;
    public static bool operator <(Hash left, Hash right) => left.CompareTo(right) < 0;
    public static bool operator <=(Hash left, Hash right) => left.CompareTo(right) <= 0;
}