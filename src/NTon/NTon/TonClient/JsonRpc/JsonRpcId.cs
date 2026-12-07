using System.Text.Json.Serialization;

namespace NTon.TonClient.JsonRpc;

/// <summary>
/// Represents a JSON-RPC request/response ID as defined in the JSON-RPC 2.0 specification.
/// The ID can be a string, number, or null (for notifications).
/// </summary>
/// <seealso href="https://www.jsonrpc.org/specification"/>
[JsonConverter(typeof(JsonRpcIdConverter))]
public readonly struct JsonRpcId : IEquatable<JsonRpcId>
{
    /// <summary>
    /// Returns a null JSON-RPC ID, used for notifications.
    /// </summary>
    public static JsonRpcId Null => default;

    /// <summary>
    /// Indicates whether this instance has a value (true) or represents a null ID (false).
    /// </summary>
    public bool HasValue { get; }

    /// <summary>
    /// Gets the numeric value if this ID is a number, otherwise null.
    /// </summary>
    public long? NumberValue => _value as long?;

    /// <summary>
    /// Gets the string value if this ID is a string, otherwise null.
    /// </summary>
    public string? StringValue => _value as string;

    private readonly object? _value;

    /// <summary>
    /// Creates a JSON-RPC ID from an integer.
    /// </summary>
    /// <param name="id">The integer ID value.</param>
    public JsonRpcId(long id)
    {
        _value = id;
        HasValue = true;
    }

    /// <summary>
    /// Creates a JSON-RPC ID from a string.
    /// </summary>
    /// <param name="id">The string ID value (must not be null or empty).</param>
    /// <exception cref="ArgumentException">Thrown when id is null or empty.</exception>
    public JsonRpcId(string id)
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        _value = id;
        HasValue = true;
    }
    public bool Equals(JsonRpcId other) => HasValue == other.HasValue && Equals(_value, other._value);
    public override bool Equals(object? obj) => obj is JsonRpcId other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(HasValue, _value);
    public override string? ToString() => _value?.ToString();

    /// <summary>
    /// Compares two JsonRpcId instances for equality.
    /// </summary>
    public static bool operator ==(JsonRpcId a, JsonRpcId b) => a.Equals(b);

    /// <summary>
    /// Compares two JsonRpcId instances for inequality.
    /// </summary>
    public static bool operator !=(JsonRpcId a, JsonRpcId b) => !a.Equals(b);

    /// <summary>
    /// Implicitly converts a string to a JsonRpcId.
    /// </summary>
    /// <param name="id">The string ID (must not be null or empty).</param>
    public static implicit operator JsonRpcId(string id) => new(id);

    /// <summary>
    /// Implicitly converts a long to a JsonRpcId.
    /// </summary>
    /// <param name="id">The numeric ID.</param>
    public static implicit operator JsonRpcId(long id) => new(id);

    /// <summary>
    /// Implicitly converts an int to a JsonRpcId.
    /// </summary>
    /// <param name="id">The numeric ID.</param>
    public static implicit operator JsonRpcId(int id) => new(id);
}