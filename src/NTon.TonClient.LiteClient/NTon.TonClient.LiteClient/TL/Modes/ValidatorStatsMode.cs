namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum ValidatorStatsMode : uint
{
    None = 0,

    /// <summary>
    /// mode.0
    /// </summary>
    StartAfter = 1,

    /// <summary>
    /// mode.2
    /// </summary>
    ModifiedAfter = 4
}