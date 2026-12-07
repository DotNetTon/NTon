using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<TonApiDexType>))]
public enum TonApiDexType
{
    StonFi,
    DeDust,
    MegaTonFi
}