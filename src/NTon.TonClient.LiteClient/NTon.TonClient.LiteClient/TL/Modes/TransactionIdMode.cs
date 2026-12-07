namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum TransactionIdMode : uint
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    Account = 1,

    /// <summary>
    /// mode.1
    /// </summary>
    Lt = 2,

    /// <summary>
    /// mode.2
    /// </summary>
    Hash = 4,

    /// <summary>
    /// mode.8
    /// </summary>
    WithMetadata = 256
}