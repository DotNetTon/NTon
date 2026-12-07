using System.Text.Json.Serialization;

namespace NTon.TonClient.JsonRpc;

/// <summary>
/// <para>Represents a JSON-RPC 2.0 Error object.</para>
/// <para>For server-defined errors, codes in the range -32099 to -32000 are reserved for implementation-defined server-errors.</para>
/// </summary>
/// <seealso href="https://www.jsonrpc.org/specification"/>
public readonly struct JsonRpcError
{
    /// <summary>
    /// The error code of parse error.
    /// </summary>
    public const int ParseErrorCode = -32700;

    /// <summary>
    /// The error code of invalid request.
    /// </summary>
    public const int InvalidRequestCode = -32600;

    /// <summary>
    /// The error code of method not found.
    /// </summary>
    public const int MethodNotFoundCode = -32601;

    /// <summary>
    /// The error code of invalid params.
    /// </summary>
    public const int InvalidParamCode = -32602;

    /// <summary>
    /// The error code of internal error.
    /// </summary>
    public const int InternalErrorCode = -32603;

    /// <summary>
    /// A Number that indicates the error type that occurred.
    /// </summary>
    [JsonPropertyName("code")]
    public int Code { get; init; }

    /// <summary>
    /// <para>A String providing a short description of the error.</para>
    /// <para>The message SHOULD be limited to a concise single sentence.</para>
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; init; }

    /// <summary>
    /// <para>A Primitive or Structured value that contains additional information about the error.</para>
    /// <para>This may be omitted.
    /// The value of this member is defined by the Server (e.g. detailed error information, nested errors etc.).</para>
    /// </summary>
    [JsonPropertyName("data")]
    public object? Data { get; init; }

    /// <summary>
    /// <para>Invalid JSON was received by the server.</para>
    /// <para>An error occurred on the server while parsing the JSON text.</para>
    /// </summary>
    public static JsonRpcError ParseError { get; } = new() { Code = ParseErrorCode, Message = "Parse error" };

    /// <summary>
    /// The JSON sent is not a valid Request object.
    /// </summary>
    public static JsonRpcError InvalidRequest { get; } = new() { Code = InvalidRequestCode, Message = "Invalid Request" };

    /// <summary>
    /// The method does not exist / is not available.
    /// </summary>
    public static JsonRpcError MethodNotFound { get; } = new() { Code = MethodNotFoundCode, Message = "Method not found" };

    /// <summary>
    /// Invalid method parameter(s).
    /// </summary>
    public static JsonRpcError InvalidParams { get; } = new() { Code = InvalidParamCode, Message = "Invalid params" };

    /// <summary>
    /// Internal JSON-RPC error.
    /// </summary>
    public static JsonRpcError InternalError { get; } = new() { Code = InternalErrorCode, Message = "Internal error" };
}