using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<TonApiActionStatus>))]
public enum TonApiActionStatus
{
    Ok,
    Failed
}