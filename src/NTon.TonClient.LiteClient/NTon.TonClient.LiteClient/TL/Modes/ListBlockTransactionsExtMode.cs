namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum ListBlockTransactionsExtMode : uint
{
    None = 0,

    /// <summary>
    /// mode.5
    /// </summary>
    WantProof = 32,

    /// <summary>
    /// mode.6
    /// </summary>
    ReverseOrder = 64,

    /// <summary>
    /// mode.7
    /// </summary>
    After = 128
}