namespace NTon.TonClient.TonStream.V1;

[Flags]
public enum BlockNotificationFlags
{
    None = 0,
    IncludeTransactions = 1 << 0,
    IncludeAccountStates = 1 << 1,
    IncludeBlockHeader = 1 << 2
}