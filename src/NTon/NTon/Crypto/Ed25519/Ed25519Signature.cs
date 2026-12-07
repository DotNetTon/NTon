using System.Buffers.Binary;
using System.Reflection;
using NTon.TL;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Crypto.Ed25519;

/// <summary>
/// Represents a Ed25519 signature.
/// </summary>
[TLSchema("signature:bytes = Ed25519Signature")] // not real schema
[BytesJsonConverter<Ed25519Signature>]
public record Ed25519Signature :
    IBytesConvertible<Ed25519Signature>,
    IDeserializableTLSchema,
    IDeserializableTLBSchema<Ed25519Signature>
{
    /// <summary>
    /// The number of bytes in a signature.
    /// </summary>
    public const int BytesSize = 64;

    /// <summary>
    /// The number of bits in a signature.
    /// </summary>
    public const int BitsSize = 512;

    /// <summary>
    /// The bytes of this object.
    /// </summary>
    public ReadOnlyMemory<byte> Bytes
    {
        get;
        private init
        {
            switch (value.Length)
            {
                case 0:
                    field = value;
                    _hashCode = 0;
                    break;
                case BytesSize:
                    field = value;
                    _hashCode = BinaryPrimitives.ReadInt32LittleEndian(value.Span);
                    break;
                default:
                    throw new ArgumentException(
                        $"Must have {BytesSize} bytes. Was {value.Length} bytes.",
                        nameof(Bytes)
                    );
            }
        }
    }

    /// <summary>
    /// Indicates that signature is empty (zero length);
    /// </summary>
    public bool IsEmpty => Bytes.IsEmpty;

    /// <summary>
    /// Represents an instance of the <see cref="Ed25519Signature"/> class with empty bytes.
    /// </summary>
    public static Ed25519Signature Empty { get; } = new();
    public static TLSchemaAttribute MetaData { get; } = typeof(Ed25519Signature).GetCustomAttribute<TLSchemaAttribute>()
        ?? throw new Exception($"Class '{nameof(Ed25519Signature)}' don't have attribute '{nameof(TLSchemaAttribute)}'.");
    public static uint OpCode => MetaData.OpCode;
    public string Type => MetaData.Type;

    private readonly int _hashCode;

    /// <summary>
    /// Initializes a new instance of the <see cref="Ed25519Signature"/> class with empty bytes.
    /// </summary>
    private Ed25519Signature() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Ed25519Signature"/> class from a bytes array.
    /// </summary>
    /// <param name="bytes">The bytes array.</param>
    /// <exception cref="ArgumentException"/>
    public Ed25519Signature(ReadOnlySpan<byte> bytes) => Bytes = bytes.ToArray();

    /// <param name="copy">If <see cref="bool">true</see>, the original <paramref name="bytes"/> will be copied to <see cref="Bytes"/>; otherwise it will be used.</param>
    /// <inheritdoc cref="Ed25519Signature(ReadOnlySpan{byte})"/>
    public Ed25519Signature(ReadOnlyMemory<byte> bytes, bool copy = false) => Bytes = copy ? bytes.ToArray() : bytes;

    /// <summary>
    /// Initializes a new instance of the <see cref="Ed25519Signature"/> class from data from the <see cref="TLReader"/>.
    /// </summary>
    /// <param name="reader">The TL reader.</param>
    /// <inheritdoc cref="TLReader.ReadTLArray()" path="/exception"/>
    public Ed25519Signature(ref TLReader reader) : this(reader.ReadTLArray()) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Ed25519Signature"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadBytes(int)" path="/exception"/>
    public Ed25519Signature(ref CellSlice slice) => Bytes = slice.LoadBytes(BytesSize).ToArray();
    public int GetPayloadSize() => BitsSize;
    public static Ed25519Signature Deserialize(ref CellSlice slice) => new(ref slice);
    public static Ed25519Signature FromHex(string s) => new(Convert.FromHexString(s));
    public static Ed25519Signature FromBase64(string s) => new(Convert.FromBase64String(s));
    public int GetPayloadSize(bool withOpCode) => IsEmpty ? TLArray.BlockBytesSize : 68; // TLArray.GetSize(BytesSize)
    public void Serialize(ref CellBuilder builder) => builder.StoreBytes(Bytes.Span);
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    void ITLSchema.GetHash(Span<byte> destination) => throw new NotSupportedException(nameof(Ed25519Signature));
    Hash ITLSchema.GetHash() => throw new NotSupportedException(nameof(Ed25519Signature));
    public void Serialize(ref TLWriter writer, bool withOpCode) => writer.WriteTLArray(Bytes.Span);
    public bool Verify(ReadOnlySpan<byte> data, ReadOnlySpan<byte> publicKey)
    {
        return IsEmpty
            ? throw new Ed25519Exception("Signature is empty.")
            : Ed25519KeyPair.VerifySign(publicKey, data, this);
    }
    public virtual bool Equals(Ed25519Signature? other)
        => other is not null && (ReferenceEquals(this, other) || Bytes.Span.SequenceEqual(other.Bytes.Span));
    public override int GetHashCode() => _hashCode;
    public ReadOnlySpan<byte> AsSpan() => Bytes.Span;
    public override string ToString() => ToString(BytesEncoding.Hex);
    public string ToString(BytesEncoding encoding) => BytesConvertibleCore.EncodeBytes(AsSpan(), encoding);
    public byte[] ToBytes(bool withOpCode) => TLSchemaExtensions.ToBytes(this, withOpCode);
    public int ToBytes(Span<byte> destination, bool withOpCode)
        => TLSchemaExtensions.ToBytes(this, destination, withOpCode);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new Ed25519Signature(ref reader);
}