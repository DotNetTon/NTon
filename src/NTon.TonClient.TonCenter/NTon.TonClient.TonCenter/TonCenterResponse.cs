using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.TonClient.TonCenter;

internal readonly struct TonCenterResponse
{
    [JsonPropertyName("ok")]
    public bool Ok { get; init; }

    [JsonPropertyName("result")]
    public object Result { get; init; }

    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonPropertyName("code")]
    public int Code { get; init; }
}