namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum BlockOutMsgQueueSizeMode
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    WantProof = 1
}