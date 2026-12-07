using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<NftApprovedBy>))]
public enum NftApprovedBy
{
    GetGems,
    TonKeeper
}