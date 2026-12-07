using System.Text.Json.Serialization;

namespace NTon.TonClient.TonCenter.V2;

internal readonly record struct ConfigInfo
{
    [JsonPropertyName("config")]
    public TvmStackCell Config { get; init; }
}