using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

internal readonly struct LiteServerSendMessageResult
{
    [JsonPropertyName("code")]
    public int Code { get; init; }
}