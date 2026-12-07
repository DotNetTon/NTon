using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<TonApiAuctionType>))]
public enum TonApiAuctionType
{
    [JsonStringEnumMemberName("DNS.ton")]
    DnsTon,

    [JsonStringEnumMemberName("DNS.tg")]
    DnsTg,

    [JsonStringEnumMemberName("NUMBER.tg")]
    NumberTg,

    [JsonStringEnumMemberName("getgems")]
    GetGems
}