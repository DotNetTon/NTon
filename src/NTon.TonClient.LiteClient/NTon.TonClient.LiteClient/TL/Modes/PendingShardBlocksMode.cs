namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum PendingShardBlocksMode
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    ByShard = 1
}