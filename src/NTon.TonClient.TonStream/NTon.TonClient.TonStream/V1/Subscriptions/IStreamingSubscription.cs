using System.Text.Json;

namespace NTon.TonClient.TonStream.V1;

internal interface IStreamingSubscription
{
    string NotificationMethodName { get; }
    bool Subscribed { get; }
    Task ReSubscribe();
    void PostNotify(JsonElement data, JsonSerializerOptions serializerOptions);
    void OnDisconnect();
}