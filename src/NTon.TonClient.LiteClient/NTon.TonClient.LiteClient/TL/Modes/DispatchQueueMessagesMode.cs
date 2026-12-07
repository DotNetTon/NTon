namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum DispatchQueueMessagesMode
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    WantProof = 1,

    /// <summary>
    /// mode.1
    /// </summary>
    OneAccount = 2,

    /// <summary>
    /// mode.2
    /// </summary>
    MessagesBoc = 4
}