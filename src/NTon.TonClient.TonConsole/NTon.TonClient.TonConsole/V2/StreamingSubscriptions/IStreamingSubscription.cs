using System.Text.Json;

namespace NTon.TonClient.TonConsole.V2;

internal interface IStreamingSubscription
{
    string NotifyName { get; }
    bool Subscribed { get; }
    Task ReSubscribe();
    void PostNotify(JsonElement data);
    void OnDisconnect();
}