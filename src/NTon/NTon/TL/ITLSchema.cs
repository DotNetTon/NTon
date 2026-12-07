using System.Text.Json.Serialization;
using NTon.TL.Json;

namespace NTon.TL;

/// <summary>
/// Exposes a TL schema.
/// </summary>
/// <seealso href="https://core.telegram.org/mtproto/TL"/>
public interface ITLSchema
{
    /// <summary>
    /// The metadata of this TL schema.
    /// </summary>
    static virtual TLSchemaAttribute MetaData => throw new NotSupportedException(
        $"Interface of the TL schema can't have attribute '{nameof(TLSchemaAttribute)}'."
    );

    /// <summary>
    /// <para>ID (constructor) of this TL schema.</para>
    /// <para>It generates in <see cref="TLSchemaAttribute"/>.</para>
    /// </summary>
    /// <seealso href="https://core.telegram.org/mtproto/serialize#combinators-constructors-composite-data-types"/>
    static virtual uint OpCode => 0;

    /// <summary>
    /// Indicates that this TL schema is boxed.
    /// </summary>
    /// <seealso href="https://core.telegram.org/mtproto/serialize#boxed-and-bare-types"/>
    static virtual bool IsBoxed => false;

    /// <summary>
    /// <para>The string ID of this TL schema. Uses for JSON (de)serialization.</para>
    /// <para>It generates in <see cref="TLSchemaAttribute"/>.</para>
    /// </summary>
    [JsonPropertyName(JsonPolymorphicSchemaDiscriminator.Name)]
    [JsonPropertyOrder(int.MinValue)]
    string Type { get; }

    /// <summary>
    /// Computes the number of bytes that are needed to store this TL schema.
    /// </summary>
    /// <param name="withOpCode">Use or not <see cref="OpCode"/> for size computing.</param>
    /// <returns>The size in bytes.</returns>
    int GetPayloadSize(bool withOpCode);

    /// <summary>
    /// Serializes this TL schema with specified <see cref="TLWriter"/>.
    /// </summary>
    /// <param name="writer">The TL schema writer.</param>
    /// <param name="withOpCode">Write or not <see cref="OpCode"/>.</param>
    /// <exception cref="TLWriterException"/>
    void Serialize(ref TLWriter writer, bool withOpCode);

    /// <summary>
    /// Serializes this TL schema to a byte array.
    /// </summary>
    /// <returns>The byte array contains this serialized TL schema.</returns>
    /// <inheritdoc cref="Serialize(ref TLWriter, bool)"/>
    byte[] ToBytes(bool withOpCode);

    /// <param name="destination">The buffer to receive serialized TL schema.</param>
    /// <returns>The total number of bytes written to <paramref name="destination"/>.</returns>
    /// <inheritdoc cref="ToBytes(bool)"/>
    int ToBytes(Span<byte> destination, bool withOpCode);

    /// <summary>
    /// Computes a SHA256 hash of this TL schema.
    /// </summary>
    /// <remarks>It will be the SHA256 hash of the byte array that contains this serialized TL scheme.</remarks>
    /// <param name="destination">The buffer to receive the hash value.</param>
    /// <exception cref="TLWriterException"/>
    /// <exception cref="ArgumentException"/>
    void GetHash(Span<byte> destination);

    /// <inheritdoc cref="GetHash(Span{byte})"/>
    /// <returns>The SHA256 hash of this TL schema.</returns>
    Hash GetHash();

    /// <summary>
    /// Computes the number of bytes that are needed to store the passed TL schema.
    /// </summary>
    /// <param name="schema">The TL schema for checking for nullable.</param>
    /// <param name="withOpCode">Use or not <see cref="OpCode"/> for size computing.</param>
    /// <returns>The number of bytes. If the schema is null, it will return 0.</returns>
    public static int GetPayloadSize(ITLSchema? schema, bool withOpCode)
        => schema?.GetPayloadSize(withOpCode) ?? 0;

    /// <summary>
    /// Computes the size in bytes of the passed structure.
    /// </summary>
    /// <typeparam name="T">The type of structure.</typeparam>
    /// <param name="value">The structure for checking for nullable.</param>
    /// <param name="size">The size in bytes if the structure isn't null.</param>
    /// <returns>The size in bytes. If the structure is null, it will return 0.</returns>
    public static int GetPayloadSize<T>(T? value, int size)
        where T : struct
        => value.HasValue ? size : 0;

    /// <summary>
    /// Computes the size in bytes of the passed list of TL schemas.
    /// </summary>
    /// <param name="schemas">The list of TL schemas.</param>
    /// <param name="withOpCode">Use or not <see cref="OpCode"/> for size computing.</param>
    /// <returns>The size in bytes. If the list is null, it will return 0; otherwise, but empty, it will return 4.</returns>
    public static int GetPayloadSize<T>(IEnumerable<T>? schemas, bool withOpCode)
        where T : ITLSchema
    {
        if (schemas is null)
            return 0;

        int size = 4; // size of int32 (count of elements)

        foreach (T schema in schemas)
            size += schema.GetPayloadSize(withOpCode);

        return size;
    }
}