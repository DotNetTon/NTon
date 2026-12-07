namespace NTon.TonClient.TonStream.V1;

[Flags]
public enum AccountNotificationFlags
{
    None = 0,
    IncludeTransactions = 1 << 0,
    IncludeAccountStates = 1 << 1
}