namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum BlockHeaderMode : uint
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    WithStateUpdate = 1,

    /// <summary>
    /// mode.1
    /// </summary>
    WithValueFlow = 2,

    /// <summary>
    /// mode.2
    /// </summary>
    Mode2 = 4,

    /// <summary>
    /// mode.3
    /// </summary>
    WithExtra = 16,

    /// <summary>
    /// mode.4
    /// </summary>
    WithShardHashes = 32,

    /// <summary>
    /// mode.5
    /// </summary>
    WithPrevBlkSignatures = 64
}