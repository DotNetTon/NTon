namespace NTon.TonClient;

/// <summary>
/// Represents errors that occur during TON client request execution.
/// </summary>
public class TonClientException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TonClientException"/> class.
    /// </summary>
    public TonClientException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TonClientException"/> class with a specified error message.
    /// </summary>
    /// <inheritdoc/>
    public TonClientException(string message) : base(message) { }
}