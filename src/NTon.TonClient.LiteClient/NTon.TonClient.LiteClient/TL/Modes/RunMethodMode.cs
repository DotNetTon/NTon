namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum RunMethodMode : uint
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    ShardProof = 1,

    /// <summary>
    /// mode.1
    /// </summary>
    StateProof = 2,

    /// <summary>
    /// mode.2
    /// </summary>
    Result = 4,

    /// <summary>
    /// mode.3
    /// </summary>
    InitC7 = 8,

    /// <summary>
    /// mode.4
    /// </summary>
    LibExtras = 16
}