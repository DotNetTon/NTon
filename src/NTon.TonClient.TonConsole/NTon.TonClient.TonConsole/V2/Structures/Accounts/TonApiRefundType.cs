using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<TonApiRefundType>))]
public enum TonApiRefundType
{
    [JsonStringEnumMemberName("DNS.ton")]
    DnsTon,

    [JsonStringEnumMemberName("DNS.tg")]
    DnsTg,

    [JsonStringEnumMemberName("GetGems")]
    GetGems
}