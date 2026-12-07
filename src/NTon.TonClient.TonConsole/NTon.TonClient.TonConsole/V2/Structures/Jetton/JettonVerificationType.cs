using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<JettonVerificationType>))]
public enum JettonVerificationType
{
    None,
    BlackList,
    WhiteList
}