using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ApyHistory</remarks>
public readonly record struct ApyHistory
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apy")]
    public decimal? Apy { get; init; }

    [JsonPropertyName("time")]
    public uint Time { get; init; }
}