using System.Text.Json.Serialization;

namespace NTon.TonClient.JsonRpc;

/// <summary>
/// Represents a JSON-RPC 2.0 message (Request, Notification, Response, or Error Response).
/// </summary>
/// <seealso href="https://www.jsonrpc.org/specification"/>
public readonly struct JsonRpcMessage
{
    /// <summary>
    /// The version of JSON-RPC protocol.
    /// </summary>
    public const string Version = "2.0";

    /// <summary>
    /// <para>A String specifying the version of the JSON-RPC protocol.</para>
    /// <para>MUST be exactly "2.0".</para>
    /// </summary>
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; }

    /// <summary>
    /// <para>A String containing the name of the method to be invoked.</para>
    /// <para>MUST exist for Requests and Notifications.</para>
    /// <para>MUST NOT exist for Responses.</para>
    /// </summary>
    [JsonPropertyName("method")]
    public string? Method { get; init; }

    /// <summary>
    /// <para>A Structured value that holds the parameter values to be used during the invocation of the method.</para>
    /// <para>This member MAY be omitted for Requests and Notifications.</para>
    /// <para>MUST NOT exist for Responses.</para>
    /// </summary>
    [JsonPropertyName("params")]
    public object? Params { get; init; }

    /// <summary>
    /// <para>This member is REQUIRED on success Responses.</para>
    /// <para>This member MUST NOT exist if there was an error invoking the method.</para>
    /// <para>The value of this member is determined by the method invoked on the Server.</para>
    /// </summary>
    [JsonPropertyName("result")]
    public object? Result { get; init; }

    /// <summary>
    /// <para>This member is REQUIRED on error Responses.</para>
    /// <para>This member MUST NOT exist if there was no error triggered during invocation.</para>
    /// </summary>
    [JsonPropertyName("error")]
    public JsonRpcError? Error { get; init; }

    /// <summary>
    /// <para>An identifier established by the Client that MUST contain a String, Number, or NULL value if included.</para>
    /// <para>If it is not included it is assumed to be a notification.</para>
    /// <para>The value SHOULD normally not be Null and Numbers SHOULD NOT contain fractional parts.</para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonPropertyName("id")]
    public JsonRpcId Id { get; init; }

    /// <summary>
    /// Validates that the JSON-RPC protocol version is exactly "2.0".
    /// </summary>
    /// <returns><see cref="bool">true</see> if the <see cref="JsonRpc"/> member equals "2.0", otherwise <see cref="bool">false</see>.</returns>
    public bool IsValid() => JsonRpc == Version;

    /// <summary>
    /// <para>Determines if the message is a Request.</para>
    /// <para>A Request has a <see cref="Method"/>, an <see cref="Id"/> (must not be null), and no <see cref="Result"/> or <see cref="Error"/>.</para>
    /// </summary>
    /// <returns><see cref="bool">true</see> if this is a valid JSON-RPC Request, otherwise <see cref="bool">false</see>.</returns>
    public bool IsRequest() => Id.HasValue && Method is not null && Result is null && !Error.HasValue;

    /// <summary>
    /// <para>Determines if the message is a Notification.</para>
    /// <para>A Notification is a Request object without an <see cref="Id"/>.</para>
    /// </summary>
    /// <returns><see cref="bool">true</see> if this is a valid JSON-RPC Notification, otherwise <see cref="bool">false</see>.</returns>
    public bool IsNotification() => !Id.HasValue && Method is not null && Result is null && !Error.HasValue;

    /// <summary>
    /// <para>Determines if the message is a Success Response.</para>
    /// <para>When a rpc call is made, the Server MUST reply with a Response, except for in the case of Notifications.
    /// The Response is expressed as a single JSON Object, with the <see cref="Result"/> member REQUIRED on success.
    /// Either the <see cref="Result"/> member or <see cref="Error"/> member MUST be included, but both members MUST NOT be included.</para>
    /// </summary>
    /// <returns><see cref="bool">true</see> if this is a valid Success Response, otherwise <see cref="bool">false</see>.</returns>
    public bool IsSuccessResponse() => Id.HasValue && Result is not null && !Error.HasValue;

    /// <summary>
    /// <para>Determines if the message is an Error Response.</para>
    /// <para>The <see cref="Error"/> member is REQUIRED on error.
    /// The <see cref="Error"/> member MUST NOT exist if there was no error triggered during invocation.
    /// If there was an error in detecting the id in the Request object (e.g. Parse error/Invalid Request), it MUST be Null.</para>
    /// </summary>
    /// <returns><see cref="bool">true</see> if this is a valid Error Response, otherwise <see cref="bool">false</see>.</returns>
    public bool IsErrorResponse() => Error.HasValue && Result is null;

    /// <summary>
    /// Creates a new JSON-RPC Request message.
    /// </summary>
    /// <param name="id">Request identifier (must be unique for the session).</param>
    /// <param name="method">The method name to invoke.</param>
    /// <param name="params">Optional parameters for the method.</param>
    /// <returns>A new JsonRpcMessage configured as a Request.</returns>
    /// <exception cref="ArgumentException"/>
    public static JsonRpcMessage CreateRequest(JsonRpcId id, string method, object? @params = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(method);

        return new JsonRpcMessage
        {
            JsonRpc = Version,
            Id = id,
            Method = method,
            Params = @params
        };
    }

    /// <summary>
    /// Creates a new JSON-RPC Notification message.
    /// </summary>
    /// <param name="method">The method name to invoke.</param>
    /// <param name="params">Optional parameters for the method.</param>
    /// <returns>A new JsonRpcMessage configured as a Notification.</returns>
    /// <exception cref="ArgumentException"/>
    public static JsonRpcMessage CreateNotification(string method, object? @params = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(method);

        return new JsonRpcMessage
        {
            JsonRpc = "2.0",
            Method = method,
            Params = @params
        };
    }

    /// <summary>
    /// Creates a new JSON-RPC Success Response message.
    /// </summary>
    /// <param name="id">The id from the original Request.</param>
    /// <param name="result">The result of the method invocation.</param>
    /// <returns>A new JsonRpcMessage configured as a Success Response.</returns>
    public static JsonRpcMessage CreateSuccessResponse(JsonRpcId id, object result)
    {
        return new JsonRpcMessage
        {
            JsonRpc = "2.0",
            Id = id,
            Result = result
        };
    }

    /// <summary>
    /// Creates a new JSON-RPC 2.0 Error Response message.
    /// </summary>
    /// <param name="error">The error object.</param>
    /// <param name="id">The id from the original Request, or null if id couldn't be detected.</param>
    /// <returns>A new JsonRpcMessage configured as an Error Response.</returns>
    public static JsonRpcMessage CreateErrorResponse(JsonRpcError error, JsonRpcId id = default)
    {
        return new JsonRpcMessage
        {
            JsonRpc = "2.0",
            Id = id,
            Error = error
        };
    }
}