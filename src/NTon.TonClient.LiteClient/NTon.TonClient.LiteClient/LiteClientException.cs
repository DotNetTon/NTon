using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient;

/// <summary>
/// Represents errors that occur during Lite client request execution.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="LiteClientException"/> class with a specified error message and code.
/// </remarks>
/// <param name="code">The error code that describes the error.</param>
/// <inheritdoc cref="TonClientException(string)"/>
public class LiteClientException(string message, int code) : TonClientException(message)
{
    /// <inheritdoc cref="Error.Code"/>
    public int Code { get; } = code;

    /// <summary>
    /// Initializes a new instance of the <see cref="LiteClientException"/> class with a specified error object.
    /// </summary>
    /// <param name="error">The error object.</param>
    public LiteClientException(Error error) : this(error.Message, error.Code) { }
}