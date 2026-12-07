namespace NTon.TonClient.LiteClient.TL;

[Flags]
public enum LookupBlockMode : uint
{
    /// <summary>
    /// mode.0
    /// </summary>
    None = 1,

    /// <summary>
    /// mode.1
    /// </summary>
    ByLt = 2,

    /// <summary>
    /// mode.2
    /// </summary>
    ByUTime = 4
}