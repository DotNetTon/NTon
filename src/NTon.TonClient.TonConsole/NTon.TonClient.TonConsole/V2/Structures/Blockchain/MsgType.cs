using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

[JsonConverter(typeof(JsonStringEnumConverter<MsgType>))]
public enum MsgType
{
    [JsonStringEnumMemberName("int_msg")]
    IntMsg,

    [JsonStringEnumMemberName("ext_in_msg")]
    ExtInMsg,

    [JsonStringEnumMemberName("ext_out_msg")]
    ExtOutMsg
}