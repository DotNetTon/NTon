namespace NTon.Adnl.Connections;

/// <summary>
/// Represents a type of ADNL client.
/// </summary>
public enum AdnlClientType
{
    /// <summary>
    /// Indicates that this client is created from an incoming request.
    /// </summary>
    Incoming,

    /// <summary>
    /// Indicates that this client is created from an outgoing request.
    /// </summary>
    Outgoing
}