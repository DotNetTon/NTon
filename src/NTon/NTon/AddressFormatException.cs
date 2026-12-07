namespace NTon;

/// <summary>
/// Represents an exception that is thrown when an error occurs while parsing a <see cref="Address">smart contract address</see>.
/// </summary>
/// <param name="message">The message that describes the error.</param>
/// <param name="invalidAddress">The parsed address.</param>
public class AddressFormatException(string message, string invalidAddress) : FormatException(message)
{
    /// <summary>
    /// The parsed address.
    /// </summary>
    public string InvalidAddress { get; } = invalidAddress;
}