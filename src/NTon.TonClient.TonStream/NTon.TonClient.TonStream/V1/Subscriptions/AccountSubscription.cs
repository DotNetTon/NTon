namespace NTon.TonClient.TonStream.V1;

public class AccountSubscription(TonStreamWebSocketClient client)
    : StreamingSubscription<AccountSubscriptionParams, AccountNotification>(client)
{
    public override string NotificationMethodName => SubscriptionName.Account;
}