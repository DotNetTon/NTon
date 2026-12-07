using System.Runtime.ExceptionServices;
using System.Text.Json.Serialization;

namespace NTon.TL.Lazy;

/// <summary>
/// Provides a container (<see cref="TLArray"/>) for data with deferred deserialization error handling.
/// The value is deserialized during instance creation, but any exceptions that occur during deserialization
/// are deferred and thrown only when the <see cref="Value"/> property is first accessed.
/// </summary>
/// <typeparam name="T">The type of the deserialized value.</typeparam>
/// <remarks>
/// This allows safe instance creation even with potentially invalid data
/// and enables handling deserialization errors at a more appropriate point in the program.
/// The serialized data size is cached for efficient serialization operations.
/// </remarks>
public abstract class LazyTLData<T> : IEquatable<LazyTLData<T>>
    where T : notnull
{
    /// <summary>
    /// Gets the deserialized value. If an exception occurred during deserialization,
    /// it will be thrown when this property is first accessed.
    /// </summary>
    /// <exception cref="Exception"/>
    public T Value
    {
        get
        {
            _exception?.Throw();

            return field!;
        }
    }

    /// <summary>
    /// The size of the <see cref="TLArray"/> that contains the serialized <see cref="Value"/>.
    /// </summary>
    [JsonIgnore]
    public int PayloadSize { get; private init; }

    /// <summary>
    /// The size in bytes of the serialized <see cref="Value"/>.
    /// </summary>
    [JsonIgnore]
    public int DataSize
    {
        get;
        protected init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(DataSize));

            PayloadSize = TLArray.GetSize(value);
            field = value;
        }
    }

    private readonly ExceptionDispatchInfo? _exception;

    /// <summary>
    /// Initializes a new instance of a container from <see cref="TLReader"/> data.
    /// </summary>
    /// <remarks>
    /// A value will be deserialized from a <see cref="TLArray"/>
    /// and the value size will be set to the property <see cref="DataSize"/>.
    /// </remarks>
    /// <param name="reader">The TL schema reader.</param>
    protected LazyTLData(ref TLReader reader)
    {
        ReadOnlySpan<byte> bytes = reader.ReadTLArray();
        DataSize = bytes.Length;

        try
        {
            Value = DeserializeValue(bytes);
        }
        catch (Exception e)
        {
            _exception = ExceptionDispatchInfo.Capture(e);
        }
    }

    /// <summary>
    /// Initializes a new instance of a container from a value.
    /// </summary>
    /// <param name="value">The value.</param>
    protected LazyTLData(T value) => Value = value;

    /// <inheritdoc cref="ITLSchema.Serialize(ref TLWriter, bool)"/>
    public void Serialize(ref TLWriter writer)
    {
        if (_exception is not null)
        {
            throw new TLWriterException(
                $"Cannot serialize data with type '{typeof(T).Name}' because it's invalid. " +
                $"Deserialize error: {_exception.SourceException.Message}",
                ref writer
            );
        }

        TLWriter innerWriter = writer.TLArrayAsWriter(DataSize);
        SerializeValue(ref innerWriter);
        innerWriter.EndWrite();
    }

    /// <summary>
    /// Deserializes value from bytes of a <see cref="TLArray"/>.
    /// </summary>
    /// <param name="bytes">The bytes of a <see cref="TLArray"/>.</param>
    /// <returns>The deserialized value.</returns>
    protected abstract T DeserializeValue(ReadOnlySpan<byte> bytes);

    /// <summary>
    /// Serializes value to a <see cref="TLArray"/>.
    /// </summary>
    /// <param name="writer">The writer of the <see cref="TLArray"/>.</param>
    protected abstract void SerializeValue(ref TLWriter writer);
    public override bool Equals(object? obj) => Equals(obj as LazyTLData<T>);
    public bool Equals(LazyTLData<T>? other) => other is not null && Value.Equals(other.Value);
    public override int GetHashCode() => Value.GetHashCode();
}