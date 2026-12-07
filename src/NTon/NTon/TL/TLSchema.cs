using System.Buffers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using NTon.TL.Json;
using NTon.Utils;

namespace NTon.TL;

/// <summary>
/// Represents a TL schema.
/// </summary>
/// <typeparam name="TSelf">The type that override this abstract record.</typeparam>
/// <seealso href="https://docs.ton.org/develop/data-formats/tl"/>
public abstract record TLSchema<TSelf> : ITLSchema
    where TSelf : TLSchema<TSelf>
{
    public static TLSchemaAttribute MetaData { get; }
    public static uint OpCode => MetaData.OpCode;
    static bool ITLSchema.IsBoxed => false;

    [JsonPropertyName(JsonPolymorphicSchemaDiscriminator.Name)]
    [JsonPropertyOrder(int.MinValue)]
    public string Type => MetaData.Type;

    private Hash? _hash;
    static TLSchema()
    {
        MetaData = typeof(TSelf).GetCustomAttribute<TLSchemaAttribute>()
            ?? throw new Exception($"Object '{typeof(TSelf).Name}' doesn't have attribute '{nameof(TLSchemaAttribute)}'.");
    }

    /// <summary>
    /// Initializes a new instance of a TL schema with empty parameters.
    /// </summary>
    protected TLSchema() { }

    /// <summary>
    /// Clones a TL schema.
    /// This constructor don't set <see cref="_hash"/> field to prevent cloning wrong TL schema hash.
    /// </summary>
    protected TLSchema(TLSchema<TSelf> original) { }

#pragma warning disable IDE0060 // Remove unused parameter
    /// <summary>
    /// Initializes a new instance of a TL schema from <see cref="TLReader"/> data.
    /// </summary>
    /// <param name="reader">The TL schema reader.</param>
    /// <inheritdoc cref="TLReader.EndRead" path="/exception"/>
    protected TLSchema(ref TLReader reader) { }
#pragma warning restore IDE0060 // Remove unused parameter
    public virtual int GetPayloadSize(bool withOpCode) => withOpCode ? BitsHelper.BytesInInt : 0;
    public virtual void Serialize(ref TLWriter writer, bool withOpCode)
    {
        if (withOpCode)
            writer.Write(OpCode);
    }
    public byte[] ToBytes(bool withOpCode) => TLSchemaExtensions.ToBytes(this, withOpCode);
    public int ToBytes(Span<byte> destination, bool withOpCode)
        => TLSchemaExtensions.ToBytes(this, destination, withOpCode);
    public void GetHash(Span<byte> destination)
    {
        if (destination.Length < Hash.BytesSize)
            throw new ArgumentException($"Must have a size greater than {Hash.BytesSize} bytes.", nameof(destination));

        if (_hash is not null)
        {
            _hash.AsSpan().CopyTo(destination);

            return;
        }

        int payloadSize = GetPayloadSize(true);
        byte[]? arrayPoolBuffer = payloadSize > 1024 ? ArrayPool<byte>.Shared.Rent(payloadSize) : null;
        Span<byte> buffer = arrayPoolBuffer is null
            ? stackalloc byte[payloadSize]
            : arrayPoolBuffer.AsSpan(0, payloadSize);

        try
        {
            TLSchemaExtensions.ToBytes(this, buffer, true);
            SHA256.HashData(buffer, destination);
        }
        finally
        {
            if (arrayPoolBuffer is not null)
                ArrayPool<byte>.Shared.Return(arrayPoolBuffer);
        }
    }
    public Hash GetHash()
    {
        Hash? hash = _hash;

        if (hash is null)
        {
            byte[] hashBytes = new byte[Hash.BytesSize];
            GetHash(hashBytes);
            _hash = hash = new Hash(hashBytes, false);
        }

        return hash;
    }
    public virtual bool Equals(TLSchema<TSelf>? other)
    {
        if (other is null)
            return false;

        return ReferenceEquals(this, other) || Type == other.Type;
    }
    public override int GetHashCode() => Type.GetHashCode();
}