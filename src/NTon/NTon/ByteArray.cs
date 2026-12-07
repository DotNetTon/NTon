using System.Buffers.Binary;
using System.Reflection;
using NTon.TL;
using NTon.Utils;

namespace NTon;

[TLSchema("bytes data:string = Bytes")]
[BytesJsonConverter<ByteArray>]
public readonly struct ByteArray :
    IBytesConvertible<ByteArray>,
    IEquatable<ByteArray>,
    IDeserializableTLSchema
{
    /// <summary>
    /// Represents an instance of the <see cref="ByteArray"/> class with empty bytes.
    /// </summary>
    public static ByteArray Empty { get; } = new(ReadOnlyMemory<byte>.Empty);
    public static TLSchemaAttribute MetaData { get; } = typeof(ByteArray).GetCustomAttribute<TLSchemaAttribute>()
        ?? throw new Exception($"Class '{nameof(ByteArray)}' don't have attribute '{nameof(TLSchemaAttribute)}'.");
    public static uint OpCode => MetaData.OpCode;
    public string Type => MetaData.Type;
    public int Length => _bytes.Length;
    public ReadOnlySpan<byte> Span => _bytes.Span;

    private readonly ReadOnlyMemory<byte> _bytes;
    public ByteArray(ReadOnlyMemory<byte> bytes) => _bytes = bytes;
    public ByteArray(ref TLReader reader) => _bytes = reader.ReadTLArray().ToArray();
    public static ByteArray FromBase64(string s) => new(Convert.FromBase64String(s));
    public static ByteArray FromHex(string s) => new(Convert.FromHexString(s));
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ByteArray(ref reader);
    public int GetPayloadSize(bool withOpCode) => TLArray.GetSize(_bytes.Length);
    public void Serialize(ref TLWriter writer, bool withOpCode) => writer.WriteTLArray(Span);
    public byte[] ToBytes(bool withOpCode) => TLSchemaExtensions.ToBytes(this, withOpCode);
    public int ToBytes(Span<byte> destination, bool withOpCode)
        => TLSchemaExtensions.ToBytes(this, destination, withOpCode);
    public override string ToString() => ToString(BytesEncoding.Hex);
    public string ToString(BytesEncoding encoding) => BytesConvertibleCore.EncodeBytes(Span, encoding);
    public void GetHash(Span<byte> destination) => throw new NotSupportedException(nameof(ByteArray));
    public Hash GetHash() => throw new NotSupportedException(nameof(ByteArray));
    public override bool Equals(object? obj) => obj is ByteArray array && Equals(array);
    public bool Equals(ByteArray other) => Span.SequenceEqual(other.Span);
    public override int GetHashCode() => BinaryPrimitives.ReadInt32LittleEndian(Span);
    public static bool operator ==(ByteArray left, ByteArray right) => left.Equals(right);
    public static bool operator !=(ByteArray left, ByteArray right) => !left.Equals(right);
    public static implicit operator ReadOnlyMemory<byte>(ByteArray bytesArray) => bytesArray._bytes;
    public static implicit operator ByteArray(byte[] bytes) => new(bytes);
}