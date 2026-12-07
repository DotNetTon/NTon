namespace NTon.Adnl;

/// <summary>
/// Represents errors that occur during ADNL connection has network or protocol issues.
/// </summary>
public class AdnlException(string message) : Exception(message);