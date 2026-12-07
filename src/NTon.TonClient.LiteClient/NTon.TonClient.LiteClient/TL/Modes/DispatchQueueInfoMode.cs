namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum DispatchQueueInfoMode
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    WantProof = 1,

    /// <summary>
    /// mode.1
    /// </summary>
    AfterAddress = 2
}